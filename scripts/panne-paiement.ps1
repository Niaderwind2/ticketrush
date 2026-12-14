# Simule une panne du prestataire de paiement, grâce à Toxiproxy (TP résilience).
#   ./scripts/panne-paiement.ps1 lent     le prestataire répond en 8 secondes
#   ./scripts/panne-paiement.ps1 coupe    la connexion est coupée net
#   ./scripts/panne-paiement.ps1 muet     le prestataire ne répond plus du tout
#   ./scripts/panne-paiement.ps1 normal   on retire toutes les pannes
param([Parameter(Mandatory)][ValidateSet('lent', 'coupe', 'muet', 'normal')][string]$Panne)
$api = 'http://localhost:8474/proxies/paiement/toxics'
# Toxiproxy refuse les navigateurs (User-Agent « Mozilla… »), et PowerShell s'annonce comme tel : on change d'identité.
$ua = 'ticketrush-scripts'
foreach ($t in 'lent', 'coupe', 'muet') {
    try { Invoke-RestMethod -Method Delete -UserAgent $ua -Uri "$api/$t" | Out-Null } catch { }
}
$toxics = @{
    lent  = @{ name = 'lent';  type = 'latency';    stream = 'downstream'; attributes = @{ latency = 8000 } }
    coupe = @{ name = 'coupe'; type = 'reset_peer'; stream = 'downstream'; attributes = @{ timeout = 0 } }
    muet  = @{ name = 'muet';  type = 'timeout';    stream = 'downstream'; attributes = @{ timeout = 0 } }
}
if ($toxics.ContainsKey($Panne)) {
    Invoke-RestMethod -Method Post -UserAgent $ua -Uri $api -ContentType 'application/json' -Body ($toxics[$Panne] | ConvertTo-Json) | Out-Null
}
Write-Host "Paiement : $Panne"
