
using UnityEngine;
using TMPro;

public class Player1FuelUI : MonoBehaviour
{
    [SerializeField] private Player1Health player1Health;
    [SerializeField] private TMP_Text fuelText;

    private void OnEnable()
    {
        if (player1Health == null || fuelText == null)
            return;

        player1Health.FuelChanged += UpdateFuelText;

        // Display the initial fuel value.
        UpdateFuelText(player1Health.CurrentFuel);
    }

    private void OnDisable()
    {
        if (player1Health != null)
            player1Health.FuelChanged -= UpdateFuelText;
    }

    private void UpdateFuelText(float fuel)
    {
        fuelText.text = $"Player 1 Fuel: {Mathf.CeilToInt(fuel)}";
    }
}
