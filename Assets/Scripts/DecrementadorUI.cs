using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementadorUI : MonoBehaviour
{
    public TMP_InputField input_ingresonumero;
    public TextMeshProUGUI resultadotxt;

    public void RestarUno()
    {
        int numero;

        // Usar TryParse (no Parse)
        if (int.TryParse(input_ingresonumero.text, out numero))
        {
            int resultado = numero - 1;

            // Evitar negativos
            if (resultado < 0)
            {
                resultado = 0;
            }

            resultadotxt.text = "Resultado: " + resultado;
        }
        else
        {
            resultadotxt.text = "Ingresa un numero valido";
        }
    }
}