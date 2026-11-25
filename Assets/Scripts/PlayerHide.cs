using UnityEngine;

public class PlayerHide : MonoBehaviour
{
    [SerializeField] private float hiddenAlpha = 0.6f; // cât de transparent e când e ascuns

    private int bushes;          // în câte tufișuri stă acum (pot fi suprapuse)
    private SpriteRenderer sr;
    private int playerLayer;
    private int enemyLayer;

    public bool IsHidden => bushes > 0;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        playerLayer = gameObject.layer;
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    void Start() { Apply(); }

    public void EnterBush() { bushes++; Apply(); }
    public void ExitBush() { bushes = Mathf.Max(0, bushes - 1); Apply(); }

    private void Apply()
    {
        // ascuns = inamicii trec prin el, fără ciocnire și fără damage
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, IsHidden);

        if (sr != null)
        {
            Color c = sr.color;
            c.a = IsHidden ? hiddenAlpha : 1f;
            sr.color = c;
        }
    }

    void OnDisable()
    {
        // siguranță: la ieșirea din joc sau la schimbarea scenei, ciocnirile revin la normal
        bushes = 0;
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
    }
}
