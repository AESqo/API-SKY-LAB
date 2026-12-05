using UnityEngine;

public class Billboard : MonoBehaviour {
    [SerializeField] private ImageManager imageManager;
    [SerializeField] private string imageUrl;

    void Start() {
        if (imageManager != null && !string.IsNullOrEmpty(imageUrl)) {
            imageManager.GetWebImage(imageUrl, OnImageLoaded);
        }
    }
    private void OnImageLoaded(Texture2D texture) {
        if (texture != null) {
            Renderer objRenderer = GetComponent<Renderer>();
            if (objRenderer != null) {
                objRenderer.material.mainTexture = texture;
            }
        }
    }
}
