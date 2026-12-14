using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    private Camera _cam;
    private Vector2 _wasFrameCamPos;

    private Vector2 _moveValue;

    [SerializeField] private List<Background> _backgrounds = new List<Background>();

    private void Awake()
    {
        _cam = Camera.main;
        _wasFrameCamPos = new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.y);
    }

    private void Update()
    {
        _moveValue = _wasFrameCamPos - new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.y);

        if(_moveValue != new Vector2(0f,0f))
        {
            for(int i = 0; i < _backgrounds.Count; i++)
            {
                _backgrounds[i].Scroll(-_moveValue);
            }
        }

        _wasFrameCamPos = new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.y);
    }
}
