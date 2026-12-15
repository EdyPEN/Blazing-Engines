using UnityEngine;
using System.IO.Ports;
using System;

public class ArduinoController : MonoBehaviour
{
    Player2Controls player2Controls;

    SerialPort serialPort;

    void Start()
    {
        player2Controls = GetComponent<Player2Controls>();

        serialPort = new SerialPort("COM12", 9600);
        serialPort.ReadTimeout = 50;

        try
        {
            serialPort.Open();
            Debug.Log("Arduino connected!");
        }
        catch (Exception e)
        {
            Debug.LogError("Arduino connection failed: " + e.Message);
        }
    }

    void Update()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            try
            {
                string message = serialPort.ReadLine().Trim();
                Debug.Log("Arduino received: [" + message + "]");

                if (message.StartsWith("SECTION:"))
                {
                    string section = message.Substring(8);

                    switch (section)
                    {
                        case "1":
                            player2Controls.ChooseSection(1);
                            break;

                        case "2":
                            player2Controls.ChooseSection(2);
                            break;
                    }
                }
                else if (message.StartsWith("ELEMENT:"))
                {
                    string element = message.Substring(8);
                    int elementNumber = 0;

                    switch (element)
                    {
                        case "fire":
                            elementNumber = 1;
                            break;

                        case "ice":
                            elementNumber = 2;
                            break;

                        case "lightning":
                            elementNumber = 3;
                            break;

                        case "chaos":
                            elementNumber = 4;
                            break;

                        case "ground":
                            elementNumber = 5;
                            break;
                    }

                    player2Controls.ChooseElement(elementNumber);
                }
                else if (message.StartsWith("HAZARD:"))
                {
                    string hazard = message.Substring(7);
                    int typeNumber = 0;

                    switch (hazard)
                    {
                        case "traps":
                            typeNumber = 1;
                            break;

                        case "enemies":
                            typeNumber = 2;
                            break;
                    }

                    player2Controls.ChooseType(typeNumber);
                }
                else if (message == "SEND_HAZARD")
                {
                    player2Controls.PlaceHazard();
                }

            }
            catch (TimeoutException)
            {
                // No message received this frame.
            }
        }
    }

    void OnApplicationQuit()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }
    }
}
