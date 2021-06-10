function Test-Performance
{
    param([string]$scenario)
    $file = "$scenario.csv"
    $header = "par,iterations," + "total,min,max,avg,med,p90,p95," + "wait,min,max,avg,med,p90,p95"
    $header | Add-Content $file
    for ($n = 1; $n -le 502; $n = $n + 50){
        $par = $n
        k6 run script.js -e PAR=$par -e SCENARIO=$scenario
        "$par," | Add-Content -NoNewline $file
        Get-Content "$par.csv" | Add-Content $file
        del "$par.csv"
    }
}

Test-Performance -scenario "cont"
Test-Performance -scenario "burst"
