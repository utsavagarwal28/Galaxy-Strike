using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    bool isFiring = false;
    [SerializeField] GameObject[] lasers;

    [SerializeField] RectTransform crosshair;
    [SerializeField] float targetPointDistance = 250f;

    private void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        ProcessFiring();
    }

    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }

    void ProcessFiring()
    {
        foreach (GameObject laser in lasers)
        {
            var emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
        }

    }

    public void OnMousePosition(InputValue value)    
    {
        crosshair.position = value.Get<Vector2>();
        
        Vector3 targetPointPosition = new Vector3(crosshair.position.x, crosshair.position.y, targetPointDistance);
        targetPointPosition = Camera.main.ScreenToWorldPoint(targetPointPosition);

        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPointPosition - transform.position;
            laser.transform.rotation = Quaternion.LookRotation(fireDirection);
        }
    }
}
