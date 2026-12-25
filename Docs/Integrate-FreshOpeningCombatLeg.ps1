$ErrorActionPreference='Stop'
# Only execute after the final legacy-regression suite has returned to clean Edit Mode.
$project=Split-Path $PSScriptRoot -Parent
Set-Location -LiteralPath $project
$path='Assets/Scripts/FreshTitleCampaignSmokeTest.cs'
$old=[IO.File]::ReadAllText((Resolve-Path -LiteralPath $path))
$body=[IO.File]::ReadAllText((Resolve-Path -LiteralPath 'Docs/FreshOpeningCombatLeg.cs.stage'))
$backup=Join-Path $project ('Backups/FreshOpeningEnemyOn-'+(Get-Date -Format yyyyMMdd-HHmmss))
if(Test-Path -LiteralPath $backup){throw 'Existing backup path'}
New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath $path -Destination $backup
$text=$old
function Change-Exact([string]$from,[string]$to){
    if(([regex]::Matches($script:text,[regex]::Escape($from))).Count-ne 1){throw ('Missing/ambiguous exact anchor: '+$from)}
    $script:text=$script:text.Replace($from,$to)
}
Change-Exact '    static void Start()' ('    static void Start()=>Begin(false);'+[Environment]::NewLine+'    [MenuItem("Tools/Adventure QA/Run Isolated Fresh Opening Combat Walk")]'+[Environment]::NewLine+'    static void StartCombat()=>Begin(true);'+[Environment]::NewLine+'    static void Begin(bool combat)')
Change-Exact 'Set("Root",root);Set("Original",old.path);' 'Set("Combat",combat?"yes":"no");Set("Root",root);Set("Original",old.path);'
Change-Exact 'deadline=next+240;' 'deadline=next+(Get("Combat")=="yes"?420:240);'
Change-Exact 'string root=Get("Root"),original=Get("Original"),result=Get("Result");' 'string root=Get("Root"),original=Get("Original"),result=Get("Result");bool combat=Get("Combat")=="yes";Set("Combat","");'
Change-Exact '"QA-FreshTitle-"+DateTime.Now' '(combat?"QA-FreshOpeningCombat-":"QA-FreshTitle-")+DateTime.Now'
Change-Exact 'if(result=="PASSED")Debug.Log("FRESH TITLE CAMPAIGN SAVE LOOP SMOKE TEST PASSED: "+report);else Debug.LogError("FRESH TITLE CAMPAIGN SAVE LOOP SMOKE TEST "+result+" "+report);' 'string label=combat?"FRESH OPENING COMBAT WALK SMOKE TEST":"FRESH TITLE CAMPAIGN SAVE LOOP SMOKE TEST";if(result=="PASSED")Debug.Log(label+" PASSED: "+report);else Debug.LogError(label+" "+result+" "+report);'
Change-Exact '"# Fresh title to Garrison save loop\n\n"+result+"\n\nAttempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload. See editor log for each explicit assertion.\n"' '(combat?"# Fresh enemy-on opening combat walk\n\n":"# Fresh title to Garrison save loop\n\n")+result+"\n\nAttempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload."+(combat?" Also certifies uninterrupted actual input return across initial spike, recruit sword combat, Bestiary and first recovery beacon; no enemy/terrain fixture changes.":"")+" See editor log for each explicit assertion.\n"'
Change-Exact '        var files=Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories);' ('        if(Get("Combat")=="yes")foreach(var w in TraverseOpeningLeg())yield return w;'+[Environment]::NewLine+'        var files=Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories);')
Change-Exact '    static IEnumerable<double> Trial()' ($body+[Environment]::NewLine+'    static IEnumerable<double> Trial()')
[IO.File]::WriteAllText((Resolve-Path -LiteralPath $path),$text)
Write-Output "Fresh opening combat extension integrated. Backup $backup. Existing default title loop remains unchanged."
