using UnityEngine;

/// <summary>
/// 設定の項目を切り替える
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject[] _categoryPanels;

    /// <summary>
    /// 最初の項目を出す
    /// </summary>
    private void OnEnable()
    {
        ShowCategory(0);
    }

    /// <summary>
    /// 選んだ項目だけ出す
    /// </summary>
    public void ShowCategory(int index)
    {
        for (int i = 0; i < _categoryPanels.Length; i++)
        {
            if (_categoryPanels[i] != null)
            {
                _categoryPanels[i].SetActive(i == index);
            }
        }
    }
}
