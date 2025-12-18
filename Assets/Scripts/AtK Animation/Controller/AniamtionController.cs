using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] AnimationView _view;
    AnimationModel _model;

    void Start()
    {
    }

    public void Initialized(string text)
    {
        _model = new AnimationModel(text);
        _view.UpdateDisplay(text);
        _view.ShowDamage();
    }
}
