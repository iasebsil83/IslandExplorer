using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HoverController : MonoBehaviour
{
    //attr: acs
    //[SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable m_Interactable;
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;

    //attr: hover
    public List<string> currentlyHovered = new List<string>();



    //ini
    private void OnEnable() {
        //if (m_Interactor != null)
        //{
        hoverInteractor.hoverEntered.AddListener(OnHoverEntered);
        hoverInteractor.hoverExited.AddListener(OnHoverExited);
        //    m_Interactor.selectEntered.AddListener(OnSelectEntered);
        //    m_Interactor.selectExited.AddListener(OnSelectExited);
        //    m_Interactor.selectEntered.AddListener(OnSelectEntered);
        //    m_Interactor.selectExited.AddListener(OnSelectExited);
        //}

        //if (m_Interactable != null)
        //{
        //    m_Interactable.hoverEntered.AddListener(OnInteractableHoverEntered);
        //    m_Interactable.selectEntered.AddListener(OnInteractableSelectEntered);
        //    m_Interactable.activated.AddListener(OnInteractableActivated);
        //}
    }

    private void OnDisable() {
        //if (m_Interactor != null)
        //{
            hoverInteractor.hoverEntered.RemoveListener(OnHoverEntered);
            hoverInteractor.hoverExited.RemoveListener(OnHoverExited);
        //    m_Interactor.selectEntered.RemoveListener(OnSelectEntered);
        //    m_Interactor.selectExited.RemoveListener(OnSelectExited);
        //}

        //if (m_Interactable != null)
        //{
        //    m_Interactable.hoverEntered.RemoveListener(OnInteractableHoverEntered);
        //    m_Interactable.selectEntered.RemoveListener(OnInteractableSelectEntered);
        //    m_Interactable.activated.RemoveListener(OnInteractableActivated);
        //}
    }



    //events
    private void OnHoverEntered(HoverEnterEventArgs args) {
        //var interactor = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor;
        //var interactable = args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable;
        //Debug.Log($"{interactor.transform.name} began hovering {interactable.transform.name}");

        //store tgt gameobject name, if not already in
        string tgtName = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject.name;
        if(!currentlyHovered.Contains(tgtName)) { currentlyHovered.Add(tgtName); }

        //reload button 
        //if(interactable.gameObject.CompareTag("ReloadButton")) {
        //    Debug.Log("HOVERING TO RELOAD SCENE!!!");
        //}
    }

    private void OnHoverExited(HoverExitEventArgs args) {

        //clear tgt gameobject name, if in
        string tgtName = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject.name;
        if(currentlyHovered.Contains(tgtName)) { currentlyHovered.Remove(tgtName); }
    }



    //user acs
    public bool isCurrentlyHovered(string name) { return currentlyHovered.Contains(name); }



    //unused
    /*private void OnSelectEntered(SelectEnterEventArgs args)
    {
        var interactor = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor;
        var interactable = args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable;
        Debug.Log("RIGHT HAND SELECT: " + interactor.gameObject.name);
    }

    private void OnInteractableActivated(ActivateEventArgs args)
    {
        Debug.Log("RIGHT HAND ACTIVATE: " + args.gameObject.name);
    }

    // Implement other callbacks similarly
    private void OnSelectExited(SelectExitEventArgs args) { }
    private void OnInteractableHoverEntered(HoverEnterEventArgs args) { }
    private void OnInteractableSelectEntered(SelectEnterEventArgs args) { }*/
}
