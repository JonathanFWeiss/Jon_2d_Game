using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Same original baked geometry drives regional silhouettes and the
/// enlarged room-local chart. No unrelated game map is used.</summary>
public sealed class RoomFootprintView : VisualElement
{
    private static readonly Color EmptyFill=new Color(.075f,.105f,.10f,.98f);
    private static readonly Color EmptyEdge=new Color(.28f,.36f,.32f,.94f);
    private static readonly Color SeenFill=new Color(.17f,.31f,.26f,1);
    private static readonly Color SeenEdge=new Color(.62f,.80f,.68f,1);
    private static readonly Color HeroEdge=new Color(.30f,.96f,.77f,1);
    private static readonly Color RestColor=new Color(.98f,.79f,.39f,1);
    private static readonly Color RecoveryColor=new Color(.49f,.89f,.90f,1);
    private static readonly Color DoorColor=new Color(.73f,.85f,.78f,1);
    private static readonly Color GateColor=new Color(.95f,.60f,.23f,1);
    private readonly RoomMapFootprint room;
    private readonly bool detail,current;
    private readonly Vector2? hero;
    public RoomFootprintView(RoomMapFootprint footprint,bool showDetail,bool isCurrent,Vector2? heroPosition=null)
    {
        room=footprint;detail=showDetail;current=isCurrent;hero=heroPosition;
        name=showDetail?"RoomMapDetailGeometry":"room-footprint-"+(room?.scene??"unknown");
        pickingMode=PickingMode.Ignore;
        generateVisualContent+=Paint;
        RegisterCallback<GeometryChangedEvent>(_=>MarkDirtyRepaint());
    }

    public int VisibleLandmarks
    {
        get
        {
            if(room?.landmarks==null)return 0;int count=0;
            foreach(var p in room.landmarks)if(Known(p.position)&&!MarginLensReveal.IsHiddenRoute(p.requiredItem))count++;
            return count;
        }
    }

    private bool Known(Vector2 p)=>room!=null&&RoomMapProgress.IsExplored(room.scene,RoomMapAtlas.CellX(p.x),RoomMapAtlas.CellY(p.y));
    private void Paint(MeshGenerationContext context)
    {
        var painter=context.painter2D;
        if(contentRect.width<4||contentRect.height<4)return;
        if(room==null||room.cells==null||room.cells.Count==0)
        {
            Rect fallback=new Rect(8,8,Mathf.Max(1,contentRect.width-16),Mathf.Max(1,contentRect.height-16));
            DrawRect(painter,fallback,EmptyFill,current?HeroEdge:EmptyEdge,1.5f);return;
        }
        float pad=detail?24:4;
        float scale=Mathf.Min((contentRect.width-2*pad)/room.Width,(contentRect.height-2*pad)/room.Height);
        if(scale<=0)return;
        Vector2 offset=new Vector2((contentRect.width-room.Width*scale)*.5f,(contentRect.height-room.Height*scale)*.5f);
        Vector2 Point(float x,float y)=>new Vector2(offset.x+(x-room.MinX)*scale,offset.y+(room.MaxY-y)*scale);
        Vector2 PointV(Vector2 p)=>Point(p.x,p.y);
        foreach(var cell in room.cells)
        {
            float left=Mathf.Max(room.MinX,cell.x*RoomMapAtlas.CellWidth),right=Mathf.Min(room.MaxX,(cell.x+1)*RoomMapAtlas.CellWidth);
            float bottom=Mathf.Max(room.MinY,cell.y*RoomMapAtlas.CellHeight),top=Mathf.Min(room.MaxY,(cell.y+1)*RoomMapAtlas.CellHeight);
            if(right<=left||top<=bottom)continue;
            bool explored=RoomMapProgress.IsExplored(room.scene,cell.x,cell.y);
            var a=Point(left,top);var b=Point(right,bottom);var rect=Rect.MinMaxRect(a.x,a.y,b.x,b.y);
            Color fill=explored?(current?new Color(.12f,.38f,.31f):SeenFill):EmptyFill;
            // Thin internal grid separates individual discovered screen footprints.
            DrawRect(painter,rect,fill,explored?new Color(.36f,.54f,.43f):EmptyEdge,detail?.8f:.65f);
            Color outline=current?HeroEdge:explored?SeenEdge:EmptyEdge;
            float thickness=detail?2f:1.4f;
            if(!room.HasCell(cell.x-1,cell.y))Line(painter,new Vector2(a.x,a.y),new Vector2(a.x,b.y),outline,thickness);
            if(!room.HasCell(cell.x+1,cell.y))Line(painter,new Vector2(b.x,a.y),new Vector2(b.x,b.y),outline,thickness);
            if(!room.HasCell(cell.x,cell.y+1))Line(painter,new Vector2(a.x,a.y),new Vector2(b.x,a.y),outline,thickness);
            if(!room.HasCell(cell.x,cell.y-1))Line(painter,new Vector2(a.x,b.y),new Vector2(b.x,b.y),outline,thickness);
        }
        if(detail&&room.ledges!=null)
        {
            // Inner terrain is shown only in cells the player has actually traversed.
            foreach(var ledge in room.ledges)
            {
                if(!string.IsNullOrWhiteSpace(ledge.requiredItem)&&!PlayerData.HasInventoryItem(ledge.requiredItem))continue;
                int cy=RoomMapAtlas.CellY(ledge.y+1.6f);
                for(int cx=RoomMapAtlas.CellX(ledge.x1);cx<=RoomMapAtlas.CellX(ledge.x2);cx++)
                {
                    if(!RoomMapProgress.IsExplored(room.scene,cx,cy))continue;
                    float left=Mathf.Max(ledge.x1,cx*RoomMapAtlas.CellWidth),right=Mathf.Min(ledge.x2,(cx+1)*RoomMapAtlas.CellWidth);
                    if(right-left<.1f||ledge.y<room.MinY||ledge.y>room.MaxY)continue;
                    Line(painter,Point(left,ledge.y),Point(right,ledge.y),string.IsNullOrWhiteSpace(ledge.requiredItem)?new Color(.82f,.91f,.79f,.75f):new Color(.77f,.75f,1f,.90f),Mathf.Clamp(scale*.5f,1.35f,3.0f));
                }
            }
        }
        if(room.landmarks!=null)
        {
            foreach(var mark in room.landmarks)
            {
                if(!Known(mark.position)||MarginLensReveal.IsHiddenRoute(mark.requiredItem))continue;
                Color color=mark.kind=="rest"?RestColor:mark.kind=="recovery"?RecoveryColor:mark.kind=="current"?new Color(.69f,.56f,.98f):mark.kind=="wheel"?new Color(.99f,.78f,.47f):mark.kind=="dispatch"?(FieldDispatches.Claimed(mark.requiredItem)?new Color(.45f,.70f,.55f):FieldDispatches.State(mark.requiredItem)==FieldDispatches.Status.Ready?new Color(.72f,.99f,.62f):new Color(.97f,.63f,.36f)):mark.kind=="equipment"?(TravelEquipment.Owned(mark.requiredItem)?new Color(.45f,.88f,.67f):new Color(.79f,.68f,.97f)):mark.kind=="transit"||mark.kind=="burst"?(PlayerData.HasInventoryItem(mark.requiredItem)?new Color(.45f,.88f,.67f):GateColor):!string.IsNullOrWhiteSpace(mark.requiredItem)&&!PlayerData.HasInventoryItem(mark.requiredItem)?GateColor:DoorColor;
                if(mark.kind=="door")color=Draft3StoryRoute.IsLocalDoorLocked(room.scene,mark.label,mark.requiredItem)?GateColor:DoorColor;
                if(mark.kind=="spring")color=!string.IsNullOrEmpty(mark.requiredItem)&&PlayerData.HasTriggeredDiscoverableVisibility(mark.requiredItem)?new Color(.52f,.92f,.65f):new Color(.82f,.61f,.98f);
                if(mark.kind=="air")color=string.IsNullOrEmpty(mark.requiredItem)||PlayerData.HasInventoryItem(mark.requiredItem)?new Color(.95f,.88f,.51f):GateColor;
                var p=PointV(mark.position);float radius=detail?5.5f:2.8f;
                if(mark.kind=="door")DrawRect(painter,new Rect(p.x-radius*.65f,p.y-radius,2*radius*.65f,2*radius),color,new Color(.06f,.09f,.08f),1);
                else if(mark.kind=="transit")DrawRect(painter,new Rect(p.x-radius,p.y-radius*.6f,2*radius,1.2f*radius),color,new Color(.06f,.09f,.08f),1);
                else if(mark.kind=="equipment")DrawRect(painter,new Rect(p.x-radius,p.y-radius,2*radius,2*radius),color,new Color(.06f,.09f,.08f),1);
                else if(mark.kind=="dispatch")DrawRect(painter,new Rect(p.x-radius,p.y-radius*.72f,2*radius,1.44f*radius),color,new Color(.16f,.09f,.04f),1.2f);
                else Diamond(painter,p,radius,color);
            }
        }
        if(detail&&room.caches!=null)
        {
            foreach(var cache in room.caches)
            {
                if(!room.CacheVisible(cache)||cache.position.x<room.MinX||cache.position.x>room.MaxX||cache.position.y<room.MinY||cache.position.y>room.MaxY)continue;
                Vector2 p=PointV(cache.position);DrawRect(painter,new Rect(p.x-4,p.y-4,8,8),new Color(1,.78f,.26f),new Color(.25f,.13f,.03f),1.2f);
            }
        }
        if(current&&hero.HasValue&&hero.Value.x>=room.MinX&&hero.Value.x<=room.MaxX&&hero.Value.y>=room.MinY&&hero.Value.y<=room.MaxY)
        {
            Diamond(painter,PointV(hero.Value),detail?8f:4.2f,new Color(.98f,1f,.98f));
        }
    }
    private static void DrawRect(Painter2D p,Rect r,Color fill,Color stroke,float width)
    {
        p.BeginPath();p.MoveTo(new Vector2(r.xMin,r.yMin));p.LineTo(new Vector2(r.xMax,r.yMin));p.LineTo(new Vector2(r.xMax,r.yMax));p.LineTo(new Vector2(r.xMin,r.yMax));p.ClosePath();
        p.fillColor=fill;p.Fill();p.strokeColor=stroke;p.lineWidth=width;p.Stroke();
    }
    private static void Line(Painter2D p,Vector2 a,Vector2 b,Color color,float width)
    {
        p.strokeColor=color;p.lineWidth=width;p.BeginPath();p.MoveTo(a);p.LineTo(b);p.Stroke();
    }
    private static void Diamond(Painter2D p,Vector2 center,float radius,Color color)
    {
        p.BeginPath();p.MoveTo(center+Vector2.up*radius);p.LineTo(center+Vector2.right*radius);p.LineTo(center+Vector2.down*radius);p.LineTo(center+Vector2.left*radius);p.ClosePath();p.fillColor=color;p.Fill();p.strokeColor=new Color(.04f,.06f,.05f);p.lineWidth=1;p.Stroke();
    }
}
