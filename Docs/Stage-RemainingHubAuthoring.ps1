$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$a=[IO.File]::ReadAllText((Resolve-Path 'Assets/Scripts/PeacefulHubBatch1Authoring.cs'))
$a=$a.Replace('PeacefulHubBatch1Authoring','PeacefulRemainingHubAuthoring').Replace('Four individually planned additions','Eight individually planned additions').Replace('const string Sprites="Assets/Art/HubResidentsBatch1.png", Root','const string Root')
$plans=@'
        new Plan("DropfieldDispatchLanding","Sedge","AIRMAIL BAG STITCHER","sedge-airmail-stitcher","SedgeStitcher","STITCHING YARD","DropfieldsTerrain","StormPlate","FrostTop",-63.0f,5.5f,10f,(-68f,-65.9f,3f),(-65.7f,-60.8f,5.5f),(-59.65f,-58.25f,3f)),
        new Plan("DropfieldWatchPost","Hollis","RETIRED LOOKOUT","hollis-lookout","HollisLookout","OBSERVATION WALK","DropfieldsTerrain","StormPlate","FrostTop",-51.5f,6.7f,9f,(-56f,-54.5f,3f),(-54.4f,-53.05f,4.8f),(-53f,-49.9f,6.7f),(-49.7f,-48.2f,4.6f),(-48.1f,-47f,2.7f)),
        new Plan("HarvestInspectionOffice","Nib","INSPECTION CLERK","nib-inspection-clerk","NibClerk","PAPERWORK MEZZANINE","HarvestworksTerrain","IronBody","MintTop",-58.0f,5.4f,10f,(-62f,-60.5f,3f),(-60.2f,-56f,5.4f),(-55.7f,-54.2f,3f)),
        new Plan("HarvestServiceOutlet","Rollin","MAINTENANCE PORTER","rollin-maintenance-porter","RollinPorter","PIPE MAINTENANCE LOFT","HarvestworksTerrain","IronBody","MintTop",-37.1f,5.6f,10f,(-41.8f,-39.8f,3f),(-39.6f,-35.1f,5.6f),(-35f,-33.8f,3f)),
        new Plan("HarvestFreightJunction","Tally","CARGO TALLY CLERK","tally-cargo-clerk","TallyClerk","CARGO RECORDS GALLERY","HarvestworksTerrain","IronBody","MintTop",-60.0f,6.9f,11f,(-68f,-66f,3f),(-65.8f,-63.5f,4.8f),(-63.3f,-57.2f,6.9f),(-57f,-54.7f,4.7f),(-54.5f,-53.2f,3f)),
        new Plan("ArchiveErasedAnnex","Mneme","KEEPER OF FORGOTTEN SHELVES","mneme-forgotten-shelves","MnemeKeeper","FORGOTTEN READING LOFT","WaffleArchiveTerrain","IndigoBinding","ParchmentTop",-65.0f,5.4f,12f,(-69f,-67.4f,3f),(-67.2f,-62.8f,5.4f),(-62.6f,-61.6f,3f)),
        new Plan("ArchiveQuillCourt","Parch","STUDENT READER","parch-student-reader","ParchReader","STUDY BALCONY","WaffleArchiveTerrain","IndigoBinding","ParchmentTop",-42.0f,6.8f,10f,(-50f,-47f,3f),(-46.8f,-45f,4.9f),(-44.8f,-39.2f,6.8f),(-39f,-36.8f,4.9f),(-36.6f,-34.2f,3f)),
        new Plan("ExportYard","Vera","RELIEF VOLUNTEER","vera-relief-volunteer","VeraVolunteer","RELIEF BALCONY","ExportGateTerrain","PortalBasalt","GoldTop",.7f,5.5f,10f,(-4f,-2f,3f),(-1.8f,3f,5.5f),(3.2f,4.7f,3f))
'@
$a=[regex]::Replace($a,'(?s)(static readonly Plan\[\] Plans=\{).*?(\n    \};)',{param($m) $m.Groups[1].Value+"`n"+$plans+$m.Groups[2].Value})
$a=$a.Replace('Author Four Peaceful Resident Areas','Author Eight Remaining Peaceful Hubs').Replace('AssetDatabase.LoadAllAssetsAtPath(Sprites).OfType<Sprite>().ToArray()','new[]{"Assets/Art/HubResidentsBatch2.png","Assets/Art/HubResidentsBatch3.png"}.SelectMany(AssetDatabase.LoadAllAssetsAtPath).OfType<Sprite>().ToArray()').Replace('sprites.Length!=4','sprites.Length!=8').Replace('four named resident','eight named resident').Replace('PeacefulResidentAreas1-','PeacefulResidentAreasRemaining-').Replace('FOUR PEACEFUL RESIDENT AREAS','EIGHT PEACEFUL RESIDENT AREAS')
$a=[regex]::Replace($a,'(?s)        if\(p.scene=="Castle6"\)MoveLabel.*?;\s*if\(p.scene=="SyrupworksServiceTunnel"\)MoveLabel.*?;',@'
        if(p.scene=="HarvestFreightJunction")MoveLabel(All<TextMeshPro>().SingleOrDefault(x=>x.name=="Scratched freight register sign"),new Vector2(-67.8f,10.4f));
        if(p.scene=="ArchiveQuillCourt"){var board=All<FieldDispatchBoard>().SingleOrDefault();if(board!=null){var soBoard=new SerializedObject(board);var labelBoard=soBoard.FindProperty("statusLabel")?.objectReferenceValue as TMP_Text;if(labelBoard!=null){var r=labelBoard.rectTransform;r.anchoredPosition=new Vector2(r.anchoredPosition.x,2.55f);EditorUtility.SetDirty(r);}}}
'@)
$props=@'
    static void Props(Transform root,Plan p,Sprite body,Sprite edge,Material mat)
    {
        Color wood=new Color(.55f,.43f,.29f),brass=new Color(.82f,.62f,.28f),cloth=new Color(.70f,.57f,.40f),blue=new Color(.36f,.62f,.78f);float y=p.npcY,x=p.npcX;
        void S(string n,float dx,float dy,float w,float h,Color c,bool trim=false,int order=1)=>SpriteAt(root,n,new Vector2(x+dx,y+dy),trim?edge:body,new Vector2(w,h),mat,c,order,false);
        void Desk(float dx,float w){S("Workbench",dx,.62f,w,.17f,wood);S("Left leg",dx-w*.36f,.30f,.15f,.60f,wood);S("Right leg",dx+w*.36f,.30f,.15f,.60f,wood);}
        void Bench(float dx){S("Bench seat",dx,.34f,1.25f,.19f,wood);S("Bench leg",dx-.41f,.13f,.15f,.26f,wood);S("Bench leg",dx+.41f,.13f,.15f,.26f,wood);}
        switch(p.scene){
            case "DropfieldDispatchLanding": Desk(-1.55f,1.4f);S("Mailbag rack",1.45f,.85f,.12f,1.6f,wood);S("Rack crosspiece",1.45f,1.5f,1.0f,.12f,brass,true);S("Blue mailbag",1.20f,1.03f,.53f,.69f,blue);S("Folded mailbag",-1.55f,.8f,.65f,.30f,cloth);break;
            case "DropfieldWatchPost": S("Lookout tripod",1.40f,.58f,.18f,1.15f,wood);S("Telescope tube",1.40f,1.26f,1.2f,.26f,brass,true);S("Telescope lens",1.96f,1.26f,.17f,.38f,blue,true);Bench(-1.38f);break;
            case "HarvestInspectionOffice": Desk(-1.35f,1.35f);for(int i=0;i<4;i++)S("Unfiled inspection slips",-1.38f,.77f+i*.09f,.66f,.07f,cloth,true);S("Wobbly seat",1.25f,.35f,.55f,.13f,wood);S("Short chair leg",1.08f,.13f,.12f,.24f,wood);S("Chair back",1.45f,.64f,.12f,.68f,wood);break;
            case "HarvestServiceOutlet": S("Clean pipe upright",-1.6f,.68f,.24f,1.35f,brass);S("Clean pipe header",-1.18f,1.33f,1.0f,.18f,brass,true);S("Pressure gauge",-1.16f,1.53f,.38f,.38f,cloth,true);Bench(1.45f);break;
            case "HarvestFreightJunction": Desk(-1.8f,1.5f);S("Tally frame",-1.8f,1.12f,1.1f,.70f,wood);for(int i=0;i<4;i++){S("Abacus wire",-1.8f,.87f+i*.16f,1f,.045f,brass,true);S("Abacus beads",-2.02f+i*.12f,.87f+i*.16f,.30f,.10f,cloth,true);}S("Ledger crate",1.8f,.33f,.75f,.66f,wood);S("Thin ledger",1.8f,.74f,.72f,.15f,cloth,true);break;
            case "ArchiveErasedAnnex": S("Forgotten bookshelf",-1.45f,.20f,1.15f,.11f,wood);S("Forgotten bookshelf",-1.45f,.95f,1.15f,.11f,wood);for(int i=0;i<4;i++)S("Untitled spine",-1.86f+i*.23f,.56f,.17f,.58f,i%2==0?cloth:blue,true);S("Lantern stem",1.45f,.45f,.13f,.90f,wood);S("Lantern",1.45f,1.0f,.34f,.40f,brass,true);break;
            case "ArchiveQuillCourt": Desk(-1.55f,1.3f);for(int i=0;i<3;i++)S("Annotated book",-1.55f,.78f+i*.12f,.70f-i*.08f,.10f,i==1?blue:cloth,true);Bench(1.65f);break;
            case "ExportYard": Bench(-1.55f);Bench(1.60f);for(int i=0;i<3;i++)S("Folded relief blanket",1.60f,.50f+i*.16f,.76f-i*.05f,.14f,i%2==0?cloth:blue,true);break;
        }
    }
'@
$a=[regex]::Replace($a,'(?s)    static void Props\(.*?(?=    static void MoveLabel\()',{$props+"`n"})
if($a -notmatch 'VeraVolunteer' -or $a -match 'PolishOneWay|SyrupworksServiceTunnel|HubResidentsBatch1'){throw 'Author staging replacement did not match.'}
[IO.File]::WriteAllText((Join-Path $PWD 'Docs/PeacefulRemainingHubAuthoring.cs.stage'),$a,$utf)
$s=[IO.File]::ReadAllText((Resolve-Path 'Assets/Scripts/HubResidentSpriteAuthoring.cs'))
$s=$s.Replace('HubResidentSpriteAuthoring','RemainingHubResidentSpriteAuthoring').Replace('    const string Path="Assets/Art/HubResidentsBatch1.png";','').Replace('Import Four Original Hub Residents','Import Eight Remaining Hub Residents')
$s=$s.Replace('    static void Import()','    static void Import(){ImportSheet("Assets/Art/HubResidentsBatch2.png",new[]{"SedgeStitcher","HollisLookout","NibClerk","RollinPorter"},1254,1254);ImportSheet("Assets/Art/HubResidentsBatch3.png",new[]{"TallyClerk","MnemeKeeper","ParchReader","VeraVolunteer"},1218,1292);}' + "`n" + '    static void ImportSheet(string Path,string[] names,int width,int height)')
$s=[regex]::Replace($s,'(?s)var old=provider.GetSpriteRects\(\);string\[\] names=.*?var rects=new\[\]\{.*?\};','var old=provider.GetSpriteRects();var rects=new[]{new Rect(0,height/2,width/2,height/2),new Rect(width/2,height/2,width/2,height/2),new Rect(0,0,width/2,height/2),new Rect(width/2,0,width/2,height/2)};')
$s=$s.Replace('ORIGINAL FOUR HUB RESIDENTS IMPORT PASSED: ','ORIGINAL REMAINING HUB RESIDENT SHEET IMPORT PASSED: ')
[IO.File]::WriteAllText((Join-Path $PWD 'Docs/RemainingHubResidentSpriteAuthoring.cs.stage'),$s,$utf)
$q=[IO.File]::ReadAllText((Resolve-Path 'Assets/Scripts/PeacefulHubBatch1SmokeTest.cs')).Replace('PeacefulHubBatch1SmokeTest','PeacefulRemainingHubSmokeTest').Replace('PEACEFUL HUB BATCH ONE SMOKE TEST','PEACEFUL REMAINING HUB SMOKE TEST').Replace('Smoke Test Four Peaceful Hubs','Smoke Test Eight Remaining Peaceful Hubs')
$routes=@'
        ["DropfieldDispatchLanding"]=new Route("sedge-airmail-stitcher","Sedge, airmail bag stitcher",-69.1f,-57.1f,3,new[]{(-66.9f,4.74f,true),(-64.1f,7.24f,true)},new[]{(-58.9f,4.74f,false),(-57.1f,2.74f,false)},new[]{(-58.9f,4.74f,true),(-62f,7.24f,true)},new[]{(-66.9f,4.74f,false),(-69.1f,2.74f,false)}),
        ["DropfieldWatchPost"]=new Route("hollis-lookout","Hollis, retired lookout",-57.2f,-45.85f,5,new[]{(-55.25f,4.74f,true),(-53.72f,6.54f,true),(-52.35f,8.44f,true)},new[]{(-48.95f,6.34f,false),(-47.55f,4.44f,false),(-45.85f,2.74f,false)},new[]{(-47.55f,4.44f,true),(-48.95f,6.34f,true),(-50.55f,8.44f,true)},new[]{(-53.72f,6.54f,false),(-55.25f,4.74f,false),(-57.2f,2.74f,false)}),
        ["HarvestInspectionOffice"]=new Route("nib-inspection-clerk","Nib, inspection clerk",-63.1f,-53.05f,3,new[]{(-61.25f,4.74f,true),(-59.05f,7.14f,true)},new[]{(-54.95f,4.74f,false),(-53.05f,2.74f,false)},new[]{(-54.95f,4.74f,true),(-56.9f,7.14f,true)},new[]{(-61.25f,4.74f,false),(-63.1f,2.74f,false)}),
        ["HarvestServiceOutlet"]=new Route("rollin-maintenance-porter","Rollin, maintenance porter",-43.0f,-32.6f,3,new[]{(-40.8f,4.74f,true),(-38.2f,7.34f,true)},new[]{(-34.4f,4.74f,false),(-32.6f,2.74f,false)},new[]{(-34.4f,4.74f,true),(-36.0f,7.34f,true)},new[]{(-40.8f,4.74f,false),(-43.0f,2.74f,false)}),
        ["HarvestFreightJunction"]=new Route("tally-cargo-clerk","Tally, cargo tally clerk",-69.1f,-52f,5,new[]{(-67f,4.74f,true),(-64.65f,6.54f,true),(-61.1f,8.64f,true)},new[]{(-55.85f,6.44f,false),(-53.85f,4.74f,false),(-52f,2.74f,false)},new[]{(-53.85f,4.74f,true),(-55.85f,6.44f,true),(-58.9f,8.64f,true)},new[]{(-64.65f,6.54f,false),(-67f,4.74f,false),(-69.1f,2.74f,false)}),
        ["ArchiveErasedAnnex"]=new Route("mneme-forgotten-shelves","Mneme, keeper of forgotten shelves",-70.1f,-60.7f,3,new[]{(-68.2f,4.74f,true),(-66.1f,7.14f,true)},new[]{(-62.2f,4.74f,false),(-60.7f,2.74f,false)},new[]{(-62.2f,4.74f,true),(-63.9f,7.14f,true)},new[]{(-68.2f,4.74f,false),(-70.1f,2.74f,false)}),
        ["ArchiveQuillCourt"]=new Route("parch-student-reader","Parch, student reader",-51.1f,-33f,5,new[]{(-48.5f,4.74f,true),(-45.9f,6.64f,true),(-43.1f,8.54f,true)},new[]{(-37.9f,6.64f,false),(-35.4f,4.74f,false),(-33f,2.74f,false)},new[]{(-35.4f,4.74f,true),(-37.9f,6.64f,true),(-40.9f,8.54f,true)},new[]{(-45.9f,6.64f,false),(-48.5f,4.74f,false),(-51.1f,2.74f,false)}),
        ["ExportYard"]=new Route("vera-relief-volunteer","Vera, relief volunteer",-5.2f,6f,3,new[]{(-3f,4.74f,true),(-.4f,7.24f,true)},new[]{(3.95f,4.74f,false),(6f,2.74f,false)},new[]{(3.95f,4.74f,true),(1.8f,7.24f,true)},new[]{(-3f,4.74f,false),(-5.2f,2.74f,false)})
'@
$q=[regex]::Replace($q,'(?s)(static readonly Dictionary<string,Route> Routes=new Dictionary<string,Route>\{).*?(\n    \};)',{param($m) $m.Groups[1].Value+"`n"+$routes+$m.Groups[2].Value})
if($q -notmatch 'Vera, relief volunteer' -or $q -match 'Castle6|Batch1'){throw 'QA staging replacement did not match.'}
[IO.File]::WriteAllText((Join-Path $PWD 'Docs/PeacefulRemainingHubSmokeTest.cs.stage'),$q,$utf)
Write-Output 'Staged eight-hub scene author, both four-sprite import routines and eight live-input routes outside Assets.'
