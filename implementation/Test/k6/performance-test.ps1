# first start the auth server in production mode

$file="results.csv"
"par,min,max,avg,med,p90,p95" | Add-Content $file
for ($n = 0; $n -le 9; $n++){
    $par=$([math]::pow(2,$n))
    k6 run script.js --env PAR=$par
    "$par," | Add-Content -NoNewline $file
    Get-Content "$par.csv" | Add-Content $file
    del "$par.csv"
}

