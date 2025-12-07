using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door : MonoBehaviour, IInteractable
{
private bool isOpen = false;
private Vector3 rotationAngles;
private Animator mAnimator;
public void Awake()
    {
        mAnimator = GetComponent<Animator>();
    }
        public void Interact()
    {
        Toggle();
    }


        public void Toggle()
        {
                if(isOpen  == false)
                {
                    mAnimator.SetTrigger("door_opening");
                    Debug.Log("kapi acildi");
                    isOpen = true;
                    return;
                }         
                 
                if(isOpen  == true)
                {
                    mAnimator.SetTrigger("door_closing");
                    Debug.Log("kapi kapandi");
                    isOpen = false;
                    return;
                }
            
        }
}