
using UnityEngine;
using TMPro;

public class Player1FuelUI : MonoBehaviour
{
    [SerializeField] private Player1Fuel player1Fuel;
    [SerializeField] private TMP_Text fuelText;

    private void OnEnable()
    {
        if (player1Fuel == null || fuelText == null)
            return;

        player1Fuel.FuelChanged += UpdateFuelText;

        // Display the initial fuel value.
        UpdateFuelText(player1Fuel.CurrentFuel);
    }

    private void OnDisable()
    {
        if (player1Fuel != null)
            player1Fuel.FuelChanged -= UpdateFuelText;
    }

    private void UpdateFuelText(float fuel)
    {
        fuelText.text = $"Player 1 Fuel: {Mathf.CeilToInt(fuel)}";
    }
}
