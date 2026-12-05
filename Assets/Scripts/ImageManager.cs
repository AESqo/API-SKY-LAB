using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using GameAnalyticsSDK;

public class ImageManager : MonoBehaviour {
    private Dictionary<string, Texture2D> _downloadedImages = new Dictionary<string, Texture2D>();

    private void Start() {
        GameAnalytics.Initialize();
    }
    public void GetWebImage(string url, Action<Texture2D> callback) {
        if (_downloadedImages.ContainsKey(url)) {
            callback(_downloadedImages[url]);
        }
        else {
            StartCoroutine(DownloadImage(url, (Texture2D downloadedTex) => {
                if (downloadedTex != null) {
                    _downloadedImages[url] = downloadedTex;
                    GameAnalytics.NewDesignEvent("WebImageDownloaded", _downloadedImages.Count);
                }
                callback(downloadedTex);
            }));
        }
    }
    private IEnumerator DownloadImage(string url, Action<Texture2D> callback) {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success) {
            callback(DownloadHandlerTexture.GetContent(request));
        }
        else {
            Debug.LogError($"Failed to download image from {url}: {request.error}");
            callback(null);
        }
    }
}
