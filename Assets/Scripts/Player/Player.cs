using Fight;
using UnityEngine;

namespace Player
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 30f;

        Vector3 basePos;
        Vector3 targetPos;

        void Start()
        {
            CardDropFight.EAttack += Attack;
        }

        private void OnDestroy()
        {
            CardDropFight.EAttack -= Attack;
        }

        // Update is called once per frame
        void Update()
        { 
        }

        void Attack()
        {
            Vector3 newPosition = transform.localPosition;
            newPosition.x = Mathf.Lerp(
                transform.localPosition.x,
                targetPos.x,
                moveSpeed * Time.deltaTime
            );
            transform.localPosition = newPosition;

            newPosition.x = Mathf.Lerp(
                transform.localPosition.x,
                targetPos.x,
                moveSpeed * Time.deltaTime
            );
            transform.localPosition = newPosition;
        }
    }
}
