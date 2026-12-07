using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonControl : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private AudioSource audioSource;
    public bool on = false;
    public bool mouseOver = false;
    public bool held = false, holdingLeft = false;
    public List<ButtonEvent> leftClickEvents = new List<ButtonEvent>(), rightClickEvents = new List<ButtonEvent>(), hoverEnterEvents = new List<ButtonEvent>(), hoverExitEvents = new List<ButtonEvent>();
    private void Update()
    {
        holdingLeft = Input.GetMouseButton(0);
        if (!on)
        {
            return;
        }
        if (mouseOver)
        {
            if (Input.GetMouseButtonDown(0))
            {
                foreach (ButtonEvent click in hoverEnterEvents) //reset hover, then play exit
                {
                    if (click != null)
                    {
                        click.ResetButton();
                    }
                }
                foreach (ButtonEvent click in hoverExitEvents)
                {
                    if (click != null)
                    {
                        click.Click();
                    }
                }
                held = true;
                if (audioSource != null)
                {
                    Destroy(audioSource.gameObject);
                }
                audioSource = GameSettings.instance.PlaySound(GameSettings.instance.clickDownSound, 0.15f);
            }
            if (Input.GetMouseButtonDown(1))
            {
                foreach (ButtonEvent click in hoverEnterEvents) //reset hover, then play exit
                {
                    if (click != null)
                    {
                        click.ResetButton();
                    }
                }
                foreach (ButtonEvent click in rightClickEvents)
                {
                    if (click != null)
                    {
                        click.Click();
                    }
                }
            }
        }
        if (Input.GetMouseButtonDown(0))
        {
            holdingLeft = true;
        }
        if (Input.GetMouseButtonUp(0))
        {
            holdingLeft = false;
            if (held)
            {
                foreach (ButtonEvent click in hoverExitEvents)
                {
                    if (click != null)
                    {
                        click.ResetButton();
                    }
                }
                if (audioSource != null)
                {
                    Destroy(audioSource.gameObject);
                }
                audioSource = GameSettings.instance.PlaySound(GameSettings.instance.clickDownSound, 0.15f);
                if (mouseOver)
                {
                    FindAnyObjectByType<MouseControl>().hovering = false;
                    foreach (ButtonEvent click in hoverEnterEvents) //reset hover, then play exit
                    {
                        if (click != null)
                        {
                            click.Click();
                        }
                    }
                    foreach (ButtonEvent click in leftClickEvents)
                    {
                        if (click != null)
                        {
                            click.Click();
                        }
                    }
                }
                held = false;
            }
            if (!mouseOver && false)
            {
                foreach (ButtonEvent click in hoverEnterEvents)
                {
                    if (click != null)
                    {
                        click.ResetButton();
                    }
                }
                foreach (ButtonEvent click in hoverExitEvents)
                {
                    if (click != null)
                    {
                        click.Click();
                    }
                }
                if (audioSource != null)
                {
                    Destroy(audioSource.gameObject);
                }
                audioSource = GameSettings.instance.PlaySound(GameSettings.instance.clickDownSound, 0.15f);
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!Input.GetMouseButton(0))
        {
            MouseHovering();
        }
    }
    public void MouseHovering()
    {
        mouseOver = true;
        if (!on)
        {
            return;
        }
        FindAnyObjectByType<MouseControl>().hovering = true;
        foreach (ButtonEvent click in hoverExitEvents)
        {
            if (click != null)
            {
                click.ResetButton();
            }
        }
        foreach (ButtonEvent click in hoverEnterEvents)
        {
            if (click != null)
            {
                click.Click();
            }
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (FindAnyObjectByType<MouseControl>())
        {
            FindAnyObjectByType<MouseControl>().hovering = false;
        }
        mouseOver = false;
        if (!on || holdingLeft)
        {
            return;
        }
        StopAllCoroutines();
        held = false;
        foreach (ButtonEvent click in hoverEnterEvents) //reset hover, then play exit
        {
            if (click != null)
            {
                click.ResetButton();
            }
        }
        foreach (ButtonEvent click in hoverExitEvents)
        {
            if (click != null)
            {
                click.Click();
            }
        }
    }
    public void RemoveLeftClick()
    {
        leftClickEvents.Clear();
    }
    private void OnEnable()
    {
        if (!on)
        {
            return;
        }
        StopAllCoroutines();
        mouseOver = false;
        foreach (ButtonEvent click in hoverEnterEvents) //reset hover, then play exit
        {
            if (click != null)
            {
                click.ResetButton();
            }
        }
        foreach (ButtonEvent click in hoverExitEvents)
        {
            if (click != null)
            {
                click.Click();
            }
        }
    }
}
