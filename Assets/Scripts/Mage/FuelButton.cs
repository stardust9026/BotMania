
using System.Collections.Generic;
using UnityEngine;

public class FuelButton : Button
{

    public int index; // should be 0 for left color, 1 for middle color, 2 for right color

    //fuel animations
    [SerializeField] private Animator fuelAnimator;
    private List<Color> colors = new List<Color>();
    Color magenta = new Color(1f, 0f, 0.929f, 1f);
    Color cyan = new Color(1f, 0.933f, 0f, 1f);
    Color yellow = new Color(0f, 0.918f, 1f, 1f);

    protected override void Start()
    {
        base.Start();
        colors.Add(magenta);    
        colors.Add(yellow);
        colors.Add(cyan);
    }

    public override void SetShift()
    {
        shift = new Vector3(0, 0.08f, 0);
    }
    

    public override void Deselect()
    {
        ButtonUnpress();
        fuelAnimator.SetBool("isAdding", false);
    
    }

    protected override void Update()
    {
        base.Update();
        if (handSelecting == null){
            fuelAnimator.SetBool("isAdding", false);
        }
        else if (fuelAnimator.GetBool("isAdding")){
            FuelTank.Instance.Mix(colors[index], index);
        }
    }

    public override void Select()
    {
        if(MageGameManager.Instance.currentState != MageGameManager.MageGameStates.WAIT){
            fuelAnimator.SetBool("isAdding", true);
    }

        
    }
}
