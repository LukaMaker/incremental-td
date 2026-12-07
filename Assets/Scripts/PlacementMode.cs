using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlacementMode : MonoBehaviour
{
    public ButtonSpawnTower spawn;
    private List<Path> pathList;
    private bool canPlace = true, placed = false, click = false;
    private Tower tower;
    private GameObject placeText, overlay, towerPlacement;
    private List<GameObject> arcList = new List<GameObject>();
    private Transform mouse;
    private TowerControl towerControl;
    private (int, int) lastPos;
    public void Initialize(EnemySpawner enemySpawner, GameObject arc, GameObject placingText, Transform towerDescriptions, GameObject overlay, GameObject towerPlacement, TowerControl towerControl)
    {
        tower = GetComponent<Tower>();
        this.towerControl = towerControl;
        this.overlay = overlay;
        this.towerPlacement = towerPlacement;
        if (tower.isHexagon)
        {
            for (int i = 0; i < tower.hexagonCorners.Length; i++)
            {
                AngleArc(Instantiate(arc, tower.transform), tower.range, 30 + i * 60, tower.bulletSpread);
            }
        } else
        {
            AngleArc(Instantiate(arc, tower.transform), tower.range, 0, 180);
            AngleArc(Instantiate(arc, tower.transform), tower.range, tower.startAngle, tower.bulletSpread);
        }
        pathList = enemySpawner.GetActivePaths();

        placeText = Instantiate(placingText, towerDescriptions);
        transform.AddComponent<ButtonShowDescription>().descriptionObject = placeText;
        GetComponent<ButtonShowDescription>().descriptionText = placeText.GetComponent<TextWriter>();
        placeText.GetComponent<TextWriter>().Initialize();
        GetComponent<ButtonShowDescription>().Click();

        transform.AddComponent<ButtonControl>();

        mouse = FindAnyObjectByType<MouseControl>().transform;
    }
    private void AngleArc(GameObject arc, int range, float startAngle, float spread)
    {
        Image image = arc.GetComponent<Image>();
        arc.transform.localScale = Vector3.one * range;
        arc.transform.eulerAngles = Vector3.forward * (startAngle - spread);
        image.fillAmount = 2 * spread / 360;
    }

    void Update()
    {
        if (placed)
        {
            return;
        }
        //stay on cursor
        transform.position = new Vector3(Mathf.Round(mouse.position.x * 4)/4, Mathf.Round(mouse.position.y*4)/4, 0);

        //keep description on
        if (placeText != null)
        {
            placeText.transform.position = transform.position + Vector3.up * 2 + Vector3.left * 2;
        }

        canPlace = true;
        foreach (Path path in pathList)
        {
            List<(int, int)> coordiantes = path.GetCoordinateList();
            //cant place in 3x3 around tower
            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    if (coordiantes.Contains((Mathf.RoundToInt(4 * transform.position.x + i), Mathf.RoundToInt(4 * transform.position.y + j))))
                    {
                        canPlace = false; break;
                    }
                }
            }
        }
        //cant place in base
        if (transform.position.x <= 1 && transform.position.x >= -1 && transform.position.y <= 1 && transform.position.y >= -1)
        {
            canPlace = false;
        }
        //cant place on other towers
        if (towerControl.TakenSpots().Contains((Mathf.RoundToInt(4 * transform.position.x), Mathf.RoundToInt(4 * transform.position.y))))
        {
            canPlace = false;
        }

        if (canPlace)
        {
            GetComponent<Image>().color = new Vector4(0, 1, 0, 1);
            GetComponent<SpriteRenderer>().color = new Vector4(0, 1, 0, 1);
            foreach (Image im in transform.GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(0, 1, 0, im.color.a);
            }
        } else
        {
            GetComponent<Image>().color = new Vector4(1, 0, 0, 1);
            GetComponent<SpriteRenderer>().color = new Vector4(1, 0, 0, 1);
            foreach (Image im in transform.GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(1, 0, 0, im.color.a);
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            //overlay.SetActive(true);
            towerPlacement.SetActive(true);
            placeText.GetComponent<TextWriter>().ResetText();
            spawn.enabled = false;
            spawn.enabled = true;
            Destroy(placeText);
            Destroy(gameObject);
        }
        if (Input.GetMouseButtonDown(0))
        {
            click = true;
        }
        if (canPlace && click)
        {
            if (Input.GetMouseButtonUp(0))
            {
                lastPos = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
                towerControl.PlaceTower(lastPos, tower);
                towerControl.towerCounts[tower.id]--;

                //overlay.SetActive(true);
                towerPlacement.SetActive(true);
                placed = true;
                placeText.GetComponent<TextWriter>().ResetText();

                GetComponent<Image>().color = new Vector4(1, 1, 1, 1);
                GetComponent<SpriteRenderer>().color = new Vector4(1, 1, 1, 1);
                foreach (Image im in transform.GetComponentsInChildren<Image>())
                {
                    arcList.Add(im.gameObject);
                    im.color = new Vector4(1, 1, 1, im.color.a);
                }
                arcList.Remove(gameObject);
                if (!GetComponent<ButtonShowObject>())
                {
                    ButtonShowObject bs = transform.AddComponent<ButtonShowObject>();
                    bs.showObjects = arcList;
                    GetComponent<ButtonControl>().hoverEnterEvents.Add(bs);
                }

                if (!GetComponent<ButtonHideObject>())
                {
                    ButtonHideObject bh = transform.AddComponent<ButtonHideObject>();
                    bh.hideObjects = arcList;
                    GetComponent<ButtonControl>().hoverExitEvents.Add(bh);
                }
                ButtonShowDescription bsd;
                if (!GetComponent<ButtonShowDescription>())
                {
                    bsd = transform.AddComponent<ButtonShowDescription>();
                    GetComponent<ButtonControl>().hoverEnterEvents.Add(bsd);
                } else
                {
                    bsd = transform.GetComponent<ButtonShowDescription>();
                    GetComponent<ButtonControl>().hoverEnterEvents.Add(bsd);
                }
                bsd.descriptionObject = placeText;
                bsd.descriptionText = placeText.GetComponent<TextWriter>();
                placeText.GetComponent<TextMeshProUGUI>().text = "<i>Left click</i> to <color=#BB4>move</color> tower\n<i>Right click</i> to <color=#B44>remove</color>";
                placeText.GetComponent<TextWriter>().Initialize();
                placeText.SetActive(false);

                if (!GetComponent<RemoveTower>())
                {
                    RemoveTower removeTower = transform.AddComponent<RemoveTower>();
                    removeTower.towerControl = towerControl;
                    removeTower.id = tower.id;
                    removeTower.spawn = spawn;
                    removeTower.location = lastPos;
                    GetComponent<ButtonControl>().rightClickEvents.Add(removeTower);
                }

                if (!GetComponent<MoveTower>())
                {
                    MoveTower moveTower = transform.AddComponent<MoveTower>();
                    moveTower.placementMode = this;
                    GetComponent<ButtonControl>().leftClickEvents.Add(moveTower);
                }


                GetComponent<ButtonControl>().on = true;
                click = false;

                GameSettings.instance.PlaySound(GameSettings.instance.towerPlace, 0.1f);

                spawn.enabled = false;
                spawn.enabled = true;
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            click = false;
        }
    }
    public void SetPlaced(bool p)
    {
        placed = p;
        if (!p)
        {
            towerControl.RemoveTower(lastPos);
            towerPlacement.SetActive(false);
            towerControl.towerCounts[tower.id]++;
            GetComponent<ButtonControl>().on = false;
        }
        spawn.enabled = false;
        spawn.enabled = true;
    }
}
