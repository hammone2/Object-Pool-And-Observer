using UnityEngine;

public class ClientObserver : MonoBehaviour
{
    private BikeController _bikeController;

    void Start()
    {
        _bikeController =
            (BikeController)
            FindFirstObjectByType(typeof(BikeController));
    }

    void OnGUI()
    {
        GUILayout.Space(32);

        if (GUILayout.Button("Damage Bike"))
            if (_bikeController)
                _bikeController.TakeDamage(15.0f);

        if (GUILayout.Button("Toggle Turbo"))
            if (_bikeController)
                _bikeController.ToggleTurbo();
    }
}