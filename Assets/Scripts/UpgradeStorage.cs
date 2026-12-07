using UnityEngine;
using UnityEngine.XR;

public class UpgradeStorage : MonoBehaviour
{
    private SkillTree skillTree;
    public int curWave = 0;
    public int bits = 1000; //"bits"

    public int[] tower1 = new int[4];
    public int[] tower2 = new int[4];
    public int[] tower3 = new int[4];
    public int[] tower4 = new int[4];
    public int[] tower5 = new int[4];
    public int[] tower6 = new int[4];
    public int[] tower7 = new int[4];
    public int[] tower8 = new int[4];

    public int health1plus = 0;
    public int health5plus = 0;
    public int slow20overall = 0;
    public int slow10overall = 0;
    public int damage20overall = 0;
    public int speed15overall = 0;
    public int thorns01flat = 0;
    public int bitpassive = 0;
    public int bits20overall = 0;

    public int[] attack10 = new int[4];
    public int[] attack10mult = new int[4];
    public int[] damage01flat = new int[4];
    public int[] damage1flat = new int[4];
    public int[] killdamage = new int[4];
    public int[] damage5range = new int[4];
    public int[] speed01flat = new int[4];
    public int[] speed20mult = new int[4];
    public int[] speedrange10overall = new int[4];
    public int[] range1flat = new int[4];
    public int[] range5mult = new int[4];
    public int[] spread10mult = new int[4];
    public int[] knockback1flat = new int[4];
    public int[] projectilecount = new int[4];
    public int[] pierce = new int[4];
    public int[] bore = new int[4];
    public int[] sniper = new int[4];
    public int[] speed5multbigspread = new int[4];

    public int[] chainshots = new int[4];
    public int[] bitonhit1plus = new int[4]; 
    public int[] bitonkill5plus = new int[4];
    public void SetSkillTree(SkillTree skillTree)
    {
        this.skillTree = skillTree;
    }
    void Start()
    {
        LoadData();
    }
    public void AddBits(int bits)
    {
        this.bits += bits;
        if (skillTree != null)
        {
            skillTree.UpdateBitText();
        }
        SaveData();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.DeleteAll();
            LoadData();
        }
    }
    public int GetTowers(int id)
    {
        int count = 0;
        count += tower1[id];
        count += tower2[id];
        count += tower3[id];
        count += tower4[id];
        count += tower5[id];
        count += tower6[id];
        count += tower7[id];
        count += tower8[id];
        return count;
    }
    public int GetCountByName(string name, int id)
    {
        switch (name)
        {
            case "tower1":
                return tower1[id];
            case "tower2":
                return tower2[id];
            case "tower3":
                return tower3[id];
            case "tower4":
                return tower4[id];
            case "tower5":
                return tower5[id];
            case "tower6":
                return tower6[id];
            case "tower7":
                return tower7[id];
            case "tower8":
                return tower8[id];

            case "health1plus":
                return health1plus;
            case "health5plus":
                return health5plus;
            case "slow20overall":
                return slow20overall;
            case "slow10overall":
                return slow10overall;
            case "thorns01flat":
                return thorns01flat;
            case "bitpassive":
                return bitpassive;
            case "bits20overall":
                return bits20overall;
            case "damage20overall":
                return damage20overall;
            case "speed15overall":
                return speed15overall;
                
            case "attack10":
                    return attack10[id];
            case "attack10mult":
                return attack10mult[id];
            case "damage01flat":
                return damage01flat[id];
            case "damage1flat":
                return damage1flat[id];
            case "killdamage":
                return killdamage[id];
            case "damage5range":
                return damage5range[id]; 
            case "speed01flat":
                return speed01flat[id]; 
            case "speed20mult":
                return speed20mult[id];
            case "speedrange10overall":
                return speedrange10overall[id];
            case "range1flat":
                return range1flat[id];
            case "range5mult":
                return range5mult[id];
            case "spread10mult":
                return spread10mult[id];
            case "knockback1flat":
                return knockback1flat[id];
            case "projectilecount":
                return projectilecount[id];
            case "pierce":
                return pierce[id];
            case "bore":
                return bore[id];
            case "sniper":
                return sniper[id]; 
            case "speed5multbigspread":
                return speed5multbigspread[id];
            case "chainshots":
                return chainshots[id];
            case "bitonhit1plus":
                return bitonhit1plus[id];
            case "bitonkill5plus":
                return bitonkill5plus[id];
        }
        print("skill not found");
        return 0;
    }
    public void AddPoint(string name, int id)
    {
        switch (name)
        {
            case "tower1":
                tower1[id]++;
                return;
            case "tower2":
                tower2[id]++;
                return;
            case "tower3":
                tower3[id]++;
                return;
            case "tower4":
                tower4[id]++;
                return;
            case "tower5":
                tower5[id]++;
                return;
            case "tower6":
                tower6[id]++;
                return;
            case "tower7":
                tower7[id]++;
                return;
            case "tower8":
                tower8[id]++;
                return;

            case "health1plus":
                health1plus++;
                return;
            case "health5plus":
                health5plus++;
                return;
            case "slow20overall":
                slow20overall++;
                return;
            case "slow10overall":
                slow10overall++;
                return;
            case "thorns01flat":
                thorns01flat++;
                return;
            case "bitpassive":
                bitpassive++;
                return;
            case "bits20overall":
                bits20overall++;
                return;
            case "damage20overall":
                damage20overall++;
                return;
            case "speed15overall":
                speed15overall++;
                return;
                
            case "attack10":
                attack10[id]++;
                return;
            case "attack10mult":
                attack10mult[id]++;
                return;
            case "damage01flat":
                damage01flat[id]++;
                return;
            case "damage1flat":
                damage1flat[id]++;
                return;
            case "killdamage":
                killdamage[id]++;
                return;
            case "damage5range":
                damage5range[id]++;
                return; 
            case "speed01flat":
                speed01flat[id]++;
                return; 
            case "speed20mult":
                speed20mult[id]++;
                return;
            case "speedrange10overall":
                speedrange10overall[id]++;
                return;
            case "range1flat":
                range1flat[id]++;
                return;
            case "range5mult":
                range5mult[id]++;
                return;
            case "spread10mult":
                spread10mult[id]++;
                return;
            case "knockback1flat":
                knockback1flat[id]++;
                return;
            case "projectilecount":
                projectilecount[id]++;
                return;
            case "pierce":
                pierce[id]++;
                return;
            case "bore":
                bore[id]++;
                return;
            case "sniper":
                sniper[id]++; 
                return;
            case "speed5multbigspread":
                speed5multbigspread[id]++;
                return;
            case "chainshots":
                chainshots[id]++;
                return;
            case "bitonhit1plus":
                bitonhit1plus[id]++;
                return;
            case "bitonkill5plus":
                bitonkill5plus[id]++;
                return;
        }
        print("skill not found");
        return;
    }
    public void LoadData()
    {
        bits = PlayerPrefs.GetInt("bits", 0);
        curWave = PlayerPrefs.GetInt("curWave", 0);

        //load towers
        for (int i = 0; i < 4; i++)
        {
            string end = i.ToString();
            tower1[i] = PlayerPrefs.GetInt("tower1" + end, 0);
            tower2[i] = PlayerPrefs.GetInt("tower2" + end, 0);
            tower3[i] = PlayerPrefs.GetInt("tower3" + end, 0);
            tower4[i] = PlayerPrefs.GetInt("tower4" + end, 0);
            tower5[i] = PlayerPrefs.GetInt("tower5" + end, 0);
            tower6[i] = PlayerPrefs.GetInt("tower6" + end, 0);
            tower7[i] = PlayerPrefs.GetInt("tower7" + end, 0);
            tower8[i] = PlayerPrefs.GetInt("tower8" + end, 0);

            health1plus = PlayerPrefs.GetInt("health1plus", 0);
            health5plus = PlayerPrefs.GetInt("health5plus", 0);
            slow20overall = PlayerPrefs.GetInt("slow20overall", 0);
            slow10overall = PlayerPrefs.GetInt("slow10overall", 0);
            thorns01flat = PlayerPrefs.GetInt("thorns01flat", 0);
            bitpassive = PlayerPrefs.GetInt("bitpassive", 0);
            bits20overall = PlayerPrefs.GetInt("bits20overall", 0);
            damage20overall = PlayerPrefs.GetInt("damage20overall", 0);
            speed15overall = PlayerPrefs.GetInt("speed15overall", 0);
            
            attack10[i] = PlayerPrefs.GetInt("attack10" + end, 0);
            attack10mult[i] = PlayerPrefs.GetInt("attack10mult" + end, 0);
            damage01flat[i] = PlayerPrefs.GetInt("damage01flat" + end, 0);
            damage1flat[i] = PlayerPrefs.GetInt("damage1flat" + end, 0);
            killdamage[i] = PlayerPrefs.GetInt("killdamage" + end, 0);
            damage5range[i] = PlayerPrefs.GetInt("damage5range" + end, 0); 
            speed01flat[i] = PlayerPrefs.GetInt("speed01flat" + end, 0); 
            speed20mult[i] = PlayerPrefs.GetInt("speed20mult" + end, 0);
            speedrange10overall[i] = PlayerPrefs.GetInt("speedrange10overall" + end, 0);
            range1flat[i] = PlayerPrefs.GetInt("range1flat" + end, 0);
            range5mult[i] = PlayerPrefs.GetInt("range5mult" + end, 0);
            spread10mult[i] = PlayerPrefs.GetInt("spread10mult" + end, 0);
            knockback1flat[i] = PlayerPrefs.GetInt("knockback1flat" + end, 0);
            projectilecount[i] = PlayerPrefs.GetInt("projectilecount" + end, 0);
            pierce[i] = PlayerPrefs.GetInt("pierce" + end, 0);
            bore[i] = PlayerPrefs.GetInt("bore" + end, 0); 
            sniper[i] = PlayerPrefs.GetInt("sniper" + end, 0); 
            speed5multbigspread[i] = PlayerPrefs.GetInt("speed5multbigspread" + end, 0);
            chainshots[i] = PlayerPrefs.GetInt("chainshots" + end, 0);
            bitonhit1plus[i] = PlayerPrefs.GetInt("bitonhit1plus" + end, 0);
            bitonkill5plus[i] = PlayerPrefs.GetInt("bitonkill5plus" + end, 0);
        }
    }
    public void SaveData()
    {
        PlayerPrefs.SetInt("bits", bits);
        PlayerPrefs.SetInt("curWave", curWave);

        //save towers
        for (int i = 0; i < 4; i++)
        {
            string end = i.ToString();
            PlayerPrefs.SetInt("tower1" + end, tower1[i]);
            PlayerPrefs.SetInt("tower2" + end, tower2[i]);
            PlayerPrefs.SetInt("tower3" + end, tower3[i]);
            PlayerPrefs.SetInt("tower4" + end, tower4[i]);
            PlayerPrefs.SetInt("tower5" + end, tower5[i]);
            PlayerPrefs.SetInt("tower6" + end, tower6[i]);
            PlayerPrefs.SetInt("tower7" + end, tower7[i]);
            PlayerPrefs.SetInt("tower8" + end, tower8[i]);

            PlayerPrefs.SetInt("health1plus", health1plus);
            PlayerPrefs.SetInt("health5plus", health5plus);
            PlayerPrefs.SetInt("slow20overall", slow20overall);
            PlayerPrefs.SetInt("slow10overall", slow10overall);
            PlayerPrefs.SetInt("thorns01flat", thorns01flat);
            PlayerPrefs.SetInt("bitpassive", bitpassive);
            PlayerPrefs.SetInt("bits20overall", bits20overall);
            PlayerPrefs.SetInt("damage20overall", damage20overall);
            PlayerPrefs.SetInt("speed15overall", speed15overall);
            
            PlayerPrefs.SetInt("attack10" + end, attack10[i]);
            PlayerPrefs.SetInt("attack10mult" + end, attack10mult[i]);
            PlayerPrefs.SetInt("damage01flat" + end, damage01flat[i]);
            PlayerPrefs.SetInt("damage1flat" + end, damage1flat[i]);
            PlayerPrefs.SetInt("killdamage" + end, killdamage[i]);
            PlayerPrefs.SetInt("damage5range" + end, damage5range[i]); 
            PlayerPrefs.SetInt("speed01flat" + end, speed01flat[i]); 
            PlayerPrefs.SetInt("speed20mult" + end, speed20mult[i]);
            PlayerPrefs.SetInt("speedrange10overall" + end, speedrange10overall[i]);
            PlayerPrefs.SetInt("range1flat" + end, range1flat[i]);
            PlayerPrefs.SetInt("range5mult" + end, range5mult[i]);
            PlayerPrefs.SetInt("spread10mult" + end, spread10mult[i]);
            PlayerPrefs.SetInt("knockback1flat" + end, knockback1flat[i]);
            PlayerPrefs.SetInt("projectilecount" + end, projectilecount[i]);
            PlayerPrefs.SetInt("pierce" + end, pierce[i]);
            PlayerPrefs.SetInt("bore" + end, bore[i]); 
            PlayerPrefs.SetInt("sniper" + end, sniper[i]); 
            PlayerPrefs.SetInt("speed5multbigspread" + end, speed5multbigspread[i]);
            PlayerPrefs.SetInt("chainshots" + end, chainshots[i]);
            PlayerPrefs.SetInt("bitonhit1plus" + end, bitonhit1plus[i]);
            PlayerPrefs.SetInt("bitonkill5plus" + end, bitonkill5plus[i]);
        }
    }
}
