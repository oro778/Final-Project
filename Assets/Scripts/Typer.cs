// using UnityEngine;
// using UnityEngine.UI;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine.InputSystem;

// public class Typer : MonoBehaviour
// {
//     public Text wordOutput = null;

//     private string LeftOverWord = string.Empty;
//     private string ReocurreningWord = "light";

//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         SetReocurringWord();
//     }

//     //reads what is left of the word on screen
//     private void SetReocurringWord()
//     {
//         SetLeftOverWord(ReocurreningWord);
//     }

//     //Displays what is left of the screen
//     private void SetLeftOverWord(string newString)
//     {
//         LeftOverWord = newString;
//         wordOutput.text = LeftOverWord;
//     }

//     //self explanitory, runs 
//     private void Update()
//     {
//         CheckInput();
//     }


//     private void CheckInput()
//     {
//         if(Input.anyKeyDown)
//         {
//             string keysPressed = Input.inputString;
            
//             if (keysPressed.Length == 1)
//                 EnterLetter(keysPressed);
//         }
//     }

//     private void EnterLetter(string typedletter)
//     {
//         if(IsCorrectLetter(typedletter))
//         {
//             RemoveLetter();

//             if (IsWordComplete())
//             {
//                 SetReocurringWord();
//             }
//         }
//     }

//     private bool IsCorrectLetter(string letter)
//     {
//         return LeftOverWord.IndexOf(letter) == 0;
//     }

//     private void RemoveLetter()
//     {
//         string newString = LeftOverWord.Remove(0, 1);
//         SetLeftOverWord(newString);
//     }

//     private bool IsWordComplete()
//     {
//         return LeftOverWord.Length == 0;
//     }
// }
