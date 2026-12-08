using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TooManyCrosshairs
{
    public class Gun : MonoBehaviour
    {

        public Crosshair crosshair; //put the UI crosshair object into this field in the inspector
        public float gunRecoil;
        public float settleSpeed;
        public float maxCrossHairSize;
        public float shotsPerSecond; //how fast this gun shoots

        public Color specialColor;


        void Start()
        {

            //sets behaviour of the crosshair to match the way the gun shoots
            crosshair.SetShrinkSpeed(settleSpeed);
            crosshair.SetMaxScale(maxCrossHairSize);
        }

        void Update()
        {

            if (Input.GetButtonDown("Fire1")) // press the mouse1 / left control / controller button 1 to simulate shooting with the given recoil
            { 
            Debug.Log("Shoot");
            Shoot();
            }


            if (Input.GetKey(KeyCode.E)) // hold 'E' to show alternate textures
                ShowAlts();
            else
                HideAlts();

            if (Input.GetKey(KeyCode.Space)) //hold 'Space Bar' to display selected color/tint 
                EnableTint();
            else
                DisableTint();
        }

        void Shoot() //shoot the gun based on the fire rate set by setting shotsPerSecond
        {
            {
                crosshair.ExpandCrosshair(gunRecoil);
            }

        }

        void ShowAlts() // tells the crosshair to show the alternate textures
        {
            crosshair.ShowAlternates();
        }

        void HideAlts() // tells the crosshair to show the default textures
        {
            crosshair.HideAlternates();
        }

        void EnableTint() // tells the crosshair to show the alternate color
        {
            crosshair.EnableTint(specialColor);
        }

        void DisableTint() // tells the crosshair to show the default color
        {
            crosshair.DisableTint();
        }
    }
}
