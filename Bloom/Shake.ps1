function beginShake {
 $script:bloomShake=$false
 $script:peakX=$head.Left
 $script:directionX=0
 $script:strokes=0
 $script:watch=[Diagnostics.Stopwatch]::StartNew()
}
function trackShake {
 if(!$script:grabbing -or $script:bloomShake){return}
 $pos=$head.Left
 if($script:watch.ElapsedMilliseconds -gt 1950){beginShake;return}
 $delta=$pos-$script:peakX
 if($script:directionX*$delta -gt 0){$script:peakX=$pos;return}
 if([Math]::Abs($delta) -lt 19){return}
 $script:directionX=[Math]::Sign($delta)
 $script:peakX=$pos
 $script:strokes++
 if($script:strokes -ge 6){$script:bloomShake=$true;$single.Stop();toggleBloom}
}
function toggleBloom {
 if(!$script:bloomProc -or $script:bloomProc.HasExited){warmBloom}
 if($script:bloomStop.WaitOne(0)){[void]$script:bloomStop.Reset()}else{[void]$script:bloomStop.Set()}
}
function warmBloom {
 if($script:bloomProc -and !$script:bloomProc.HasExited){

  return
 }
 $hwnd=([Windows.Interop.WindowInteropHelper]::new($head)).Handle.ToInt64()
 $panelId=if($panel){([Windows.Interop.WindowInteropHelper]::new($panel)).EnsureHandle().ToInt64()}else{0}
 $key='OrbitBloom'+[guid]::NewGuid().ToString('N')
 if($script:bloomStop){$script:bloomStop.Dispose()}
 $script:bloomStop=[Threading.EventWaitHandle]::new($false,[Threading.EventResetMode]::ManualReset,$key)
 try{$script:bloomProc=[Diagnostics.Process]::Start($env:ORBIT_BLOOM,"$hwnd $PID $key $panelId")}
 catch{[Windows.MessageBox]::Show($_.Exception.Message)|Out-Null}
}
