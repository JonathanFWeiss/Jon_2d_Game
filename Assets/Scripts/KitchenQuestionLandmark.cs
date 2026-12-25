using UnityEngine;

/// <summary>Readiness-driven world marker; locked and already answered questions do not clutter the kitchen.</summary>
public sealed class KitchenQuestionLandmark : MonoBehaviour
{
    public string trackId;
    public GameObject marker;
    private ConversationTrack track;
    private void Start(){track=ConversationCatalog.Get(trackId);Refresh();}
    private void Update()=>Refresh();
    private void Refresh(){if(marker==null)return;bool show=track!=null&&ConversationProgress.NextAvailable(track)!=null;if(marker.activeSelf!=show)marker.SetActive(show);}
}
