using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    void Start()
    {
        CardDropFight.EDropCard += Attack;
    }

    private void OnDestroy()
    {
        CardDropFight.EDropCard -= Attack;
    }
    void Update()
    { 
    }

    void Attack()
    {
        _animator.SetTrigger("attack");


        // Instantiate card => Random Card form dictio 
        //  - Invoke in Main ?
        //  - Init Here ? 
    }
}
