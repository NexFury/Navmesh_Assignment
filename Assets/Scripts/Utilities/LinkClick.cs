using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_Text))]
public class LinkClick : MonoBehaviour, IPointerClickHandler
{
    private TMP_Text textMeshPro;

    private void Awake() => textMeshPro = GetComponent<TMP_Text>();

    public void OnPointerClick(PointerEventData eventData)
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(
            textMeshPro,
            eventData.position,
            eventData.pressEventCamera);

        if (linkIndex == -1)
            return;

        TMP_LinkInfo linkInfo = textMeshPro.textInfo.linkInfo[linkIndex];

        Application.OpenURL(linkInfo.GetLinkID());
    }
}