using System.Collections;
using System.Collections.Generic;
using Microsoft.Azure.Kinect.Sensor;
using UnityEngine;

public class ColorTargets {
    //easyTargets
    //"green": "hus", "high_hue"
    public static Dictionary<string, Color> easyTargets = new Dictionary<string, Color>{
        {"green", new Color(0.65f, 0.9f, 0.37f)},
        {"purple", new Color(0.72f, 0.38f, 0.95f)},
        {"orange", new Color(1f, 0.68f, 0.37f)}
    };

    public static int[] variance = new int[] {82, 60, 70};
    //mediumTargets
    //box appears that will be the color they need to match
    //two colors needed
    public static List<Color> mediumTargets = new List<Color>{
        new Color(0.349f, 0.909f, 0.664f),    //green rgb(89, 232, 169)
        new Color(0.600f, 0.919f, 0.408f), //green
        new Color(0.819f, 0.926f, 0.184f), //green
        
        new Color(1f, 0.634f, 0.532f), //orange
        new Color(1f, 0.667f, 0.330f), //orange
        new Color(1f, 0.731f, 0.216f), //orange
        
        new Color(0.802f, 0.500f, 0.965f), //purple
        new Color(0.900f, 0.250f, 0.947f), //purple
        new Color(0.602f, 0.418f, 0.961f), //purple

        new Color(0.436f, 0.565f, 0.972f), //dark blue
        new Color(0.293f, 0.680f, 0.981f), //blue
    };


    //hardTargets
    //3 colors needed
    public static List<Color> hardTargets = new List<Color>{
        new Color(0.777f, 0.547f, 0.629f),    //pink-ish color
        new Color(0.587f, 0.598f, 0.739f),    //blue-ish
        new Color(0.821f, 0.469f, 0.648f),      //pink-ish
        new Color(0.641f, 0.725f, 0.561f),      //pink-ish

    };

    //done a bunch
    //make your own fuel! 



}
