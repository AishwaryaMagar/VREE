// GameObject should have a MeshRenderer and MeshCollider enabled
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit;

public class ClickableDamage : XRBaseInteractable, IClickable
{
    // Init the colors for hover and click event
    Color m_HoverColor = new Color(0.0f, 0.0f, 1.0f, 1.0f); // blue as hover color
    Color m_MandatoryClickedColor = new Color(0.0f, 0.5f, 0.0f, 1.0f); // mark mandatory dmg as green
    Color m_GenericClickedColor = new Color(0.98f, 0.72f, 0.0f, 1.0f); // mark generic dmg as yellow
    Color m_OriginalColor; // whatever color this object was

    // Get its mesh renderer to access its material and color
    MeshRenderer m_Renderer;

    // exp: add quick outline to the object
    Outline m_Outline;
    Color m_OutlineColor = Color.yellow;
    float m_OutlineWidth = 10f;


    // properties of itself (i.e. mandatory, side...)
    private DamageProperties m_Properties;

    // common conditions where we should do nothing:
    // - the game's paused
    // - there's no renderer
    // - the dmg's already clicked
    private bool ShouldDoNothing()
    {
        return PauseManager.instance.isPaused ||
        GameManager.instance.IsDamageClicked(gameObject.name.GetHashCode());
    }

    // changes itself's material color
    private void ChangeColor(Color color)
    {
        if (!m_Renderer) return;
        m_Renderer.material.color = color;
    }

    // color itself based on conditions i.e. clicked, is mandatory...
    private void ConditionallyColorSelf()
    {

        // if it's clicked, color it based on whether it's mandatory or not
        if (GameManager.instance.IsDamageClicked(gameObject.name.GetHashCode()))
        {
            if (m_Properties.isMandatory)
                ChangeColor(m_MandatoryClickedColor);
            else
                ChangeColor(m_GenericClickedColor);
        }
        // or just color it with the original color
        else
        {
            ChangeColor(m_OriginalColor);
        }

    }

    // hovering the dmg colors it with the highlight color, when it's not yet clicked
    private bool isHovering = false;
    public void OnHoverEnter()
    {
        if (isHovering) return;

        isHovering = true;

        UITooltipManager.instance.ShowTooltip(gameObject.name);

        if (ShouldDoNothing()) return;
        ChangeColor(m_HoverColor);

        // exp: outline the object
        m_Outline.enabled = true;
    }

    // exiting the hovered state should color it with it's original color
    public void OnHoverExit()
    {
        if (!isHovering) return;
        isHovering = false;

        UITooltipManager.instance.HideTooltip();

        if (ShouldDoNothing()) return;
        ChangeColor(m_OriginalColor);

        // exp: clear the outline
        m_Outline.enabled = false;
    }

    // clicking on it colors it with the "correct" color, if it's mandatory
    // otherwise color it with the highlight color (or another color?)

    public void OnClicked()
    {
        if (ShouldDoNothing()) return;

        // let the score manager handle the click and all the judgement logic
        GameManager.instance.HandleClick(gameObject);

        // then conditionally color itself
        ConditionallyColorSelf();

        // clear outline
        m_Outline.enabled = false;
    }

    /* this is just to connect the original mouse functions in Monobehavior with the custom function defined in IClickable */
    void OnMouseOver()
    {
        OnHoverEnter();
    }

    void OnMouseExit()
    {
        OnHoverExit();
    }
    void OnMouseUpAsButton()
    {
        OnClicked();
    }

    // overrides to make it XR compatible
    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        OnHoverEnter();
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        OnHoverExit();
    }

    protected override void OnActivated(ActivateEventArgs args)
    {
        base.OnActivated(args);
        OnClicked();
    }

    /* init states */
    void Start()
    {
        // get itself's dmg properties
        m_Properties = GetComponent<DamageProperties>();

        // Fetch the mesh renderer component from the GameObject
        m_Renderer = GetComponent<MeshRenderer>();

        // or from the children
        if (!m_Renderer) m_Renderer = GetComponentInChildren<MeshRenderer>();

        // Fetch the original color of the GameObject
        if (m_Renderer) m_OriginalColor = m_Renderer.material.color;

        // restore the color of itself based on the clicked status
        // which is kept in the GameManager marked as dontdestroyonload
        ConditionallyColorSelf();

        // register itself to the score manager
        GameManager.instance.RegisterDamage(gameObject);

        // exp: add Outline component to the object
        m_Outline = gameObject.AddComponent<Outline>();
        m_Outline.OutlineMode = Outline.Mode.OutlineAll;
        m_Outline.OutlineWidth = m_OutlineWidth;
        m_Outline.OutlineColor = m_OutlineColor;
        m_Outline.enabled = false;
    }

}