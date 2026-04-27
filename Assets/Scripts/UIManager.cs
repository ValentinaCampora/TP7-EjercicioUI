using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{

    public TMP_InputField input_Numero;
    public TextMeshProUGUI txt_Resultado;
    int numero;
    float contador;


    // Start is called before the first frame update
    void Start()
    {
        txt_Resultado.gameObject.SetActive(false);
        contador = 0;
    }

    public void Resta (){
        if ( contador == 0){
                numero = int.Parse(input_Numero.text);
        }
        if ( numero > 0){
            numero = numero -1;
        }
        contador = contador +1;
        txt_Resultado.text = numero.ToString();
        txt_Resultado.gameObject.SetActive(true);
    }
}
