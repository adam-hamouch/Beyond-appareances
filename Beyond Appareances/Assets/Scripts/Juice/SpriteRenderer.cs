using UnityEngine;

public class SpriteOutline : MonoBehaviour, IHoverable
{
    private Renderer rend;
    private MaterialPropertyBlock mpb;
    void Start()
    {
        var child = transform.GetChild(1);
        var sr = child.GetComponent<SpriteRenderer>();

        if (sr == null)
        {
            Debug.LogWarning("Aucun SpriteRenderer trouvé sur l'enfant !");
            return;
        }
        rend = sr;

        mpb = new MaterialPropertyBlock();
    }

    public void OnHoverEnter()
    {
        SetOutline(true);
    }

    public void OnHoverExit()
    {
        SetOutline(false);
    }

    void SetOutline(bool enable)
    {
        rend.GetPropertyBlock(mpb);
        mpb.SetFloat("_OutlineEnabled", enable ? 1f : 0f);
        rend.SetPropertyBlock(mpb);
    }


    public void SetOutlineColor(Color newColor)
    {
        rend.GetPropertyBlock(mpb);
        mpb.SetColor("_OutlineColor", newColor);
        rend.SetPropertyBlock(mpb);

        //Utilisation 
        //SetOutlineColor(Color.green); // Outline vert
        //SetOutlineColor(new Color(0.2f, 0.5f, 1f, 1f)); // Outline bleu clair custom
    }


    //public void SetPlayerHoldingItem(bool isHolding)
    //{
    //    isPlayerHoldingItem = isHolding;
    //    if (isHovering && outlineSpriteRenderer != null)
    //    {
    //        var gm = GameManager.Instance;
    //        bool holding = gm != null && gm.isHoldingItem;
    //        outlineSpriteRenderer.color = holding ? holdingOutlineColor : outlineColor;
    //    }
    //}
}
