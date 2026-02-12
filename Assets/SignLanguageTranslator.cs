using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class SignLanguageTranslator : MonoBehaviour
{
    [Header("📦 DRAG 'HandContainer' HERE!")]
    public Transform handContainer; // We rotate this PARENT object now
    
    [Header("🖐 DRAG 'WhiteHand' HERE")]
    public SmartGloveReceiver handController; // We bend fingers on this object

    public TMP_InputField inputField;
    public float speed = 1.0f; 

    // --- CALIBRATION ---
    [Header("🔧 Hand Calibration")]
    [Range(0, 90)] public float hard = 70f;
    [Range(0, 90)] public float soft = 10f; 
    [Range(0, 90)] public float open = 0f;  

    [System.Serializable]
    public struct LetterPose
    {
        public string letterName;
        public float thumb, index, middle, ring, pinky;
        public float wristAngle; 

        public LetterPose(string name, float t, float i, float m, float r, float p, float wrist)
        {
            letterName = name;
            thumb = t; index = i; middle = m; ring = r; pinky = p;
            wristAngle = wrist;
        }
    }

    public List<LetterPose> alphabetLibrary = new List<LetterPose>();

    void Start()
    {
        BuildDictionary();
    }

    public void ReadInputAndSpell()
    {
        if (inputField.text == "") return;
        string text = inputField.text.ToUpper();
        StartCoroutine(SpellWord(text));
    }

    IEnumerator SpellWord(string word)
    {
        foreach (char letter in word)
        {
            PlayLetter(letter.ToString());
            yield return new WaitForSeconds(speed);
        }
    }

    void PlayLetter(string letter)
    {
        foreach (LetterPose pose in alphabetLibrary)
        {
            if (pose.letterName == letter)
            {
                // 1. Move Fingers (On the Child Hand)
                handController.thumbBend = pose.thumb;
                handController.indexBend = pose.index;
                handController.middleBend = pose.middle;
                handController.ringBend = pose.ring;
                handController.pinkyBend = pose.pinky;

                // 2. Rotate Container (The Clean Parent!)
                // We rotate on the Y axis (Up/Down) which is now guaranteed to work.
                if (handContainer != null)
                {
                    handContainer.localRotation = Quaternion.Euler(0, pose.wristAngle, 0);
                }
                
                return;
            }
        }
    }

    void BuildDictionary()
    {
        alphabetLibrary.Clear();

        // 0 = Front View
        // -60 = Side View (Try positive 60 if it turns left instead of right)
        
        // A: Front
        alphabetLibrary.Add(new LetterPose("A", open, hard, hard, hard, hard, 0));
        // B: Front
        alphabetLibrary.Add(new LetterPose("B", hard, open, open, open, open, 0));
        // C: Side View (-60)
        alphabetLibrary.Add(new LetterPose("C", 20, 40, 45, 50, 55, -60));        // H: Side View (-90)
alphabetLibrary.Add(new LetterPose("H", 90, 0, 0, 90, 90, 90));    }
}