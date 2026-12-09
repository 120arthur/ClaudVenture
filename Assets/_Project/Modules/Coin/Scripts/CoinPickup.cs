using UnityEngine;

namespace ClaudeVenture.Coin
{
    [RequireComponent(typeof(Collider))]
    public class CoinPickup : MonoBehaviour
    {
        #region Constants

        private const string PLAYER_TAG = "Player";

        #endregion

        #region Lifecycle

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(PLAYER_TAG))
            {
                Destroy(gameObject);
            }
        }

        #endregion
    }
}
