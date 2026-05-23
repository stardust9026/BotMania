# BotMania
"BotMania" is a motion-tracked experience for the Wonderlab at Give Kids the World Village.

Developed in Spring 2025 by team Dreameow.

## Dependencies
Due to file size limits, this repository does NOT contain all of the packages needed to run BotMania successfully.

We are utilizing the **Azure Kinect and Femto Bolt Examples for Unity** package. Instructions for installation are written below, but more detailed instructions, a troubleshooting guide, and package documentation can be [found here](https://rfilkov.com/2019/07/24/azure-kinect-examples-for-unity/).

Please note that the following instructions are specific for the **Orbecc Femto Bolt camera**, which is what will be installed at the Wonderlab in May 2025. It is possible for a different compatiable sensor to be used- you will need to make adjustments in installation. See previous link for more information.


<mark>If you only want to play the final build</mark>, please download the following...
1. [Azure Kinect Sensor SDK (v1.4.1)](https://download.microsoft.com/download/3/d/6/3d6d9e99-a251-4cf3-8c6a-8e108e960b4b/Azure%20Kinect%20SDK%201.4.1.exe)
    1. should be found in "C:/ProgramFiles..." after install
2. [Orbbec Viewer](https://github.com/orbbec/OrbbecSDK/releases)
3. [Orbbec K4A-Wrapper (K4A Viewer)](https://github.com/orbbec/OrbbecSDK-K4A-Wrapper/releases)
    1. <mark>Go to the ‘script’-subfolder of Orbbec’s K4A-Wrapper’s folder, open and read ‘obsensor_metadata_win10.md’. Then follow the steps in it, to make the device timestamps go through the UVC protocol. (This is one fix if the build opens, but is laggy).
    
   *******  **The above step is really important and should not be skipped**</mark> *******
     
5. [Azure Kinect Body Tracking SDK (v1.1.2)](https://www.microsoft.com/en-us/download/details.aspx?id=104221)
    1. should be found in "C:/ProgramFiles..." after install
    1. if needed, more detailed installation instructions [here](https://docs.microsoft.com/en-us/azure/Kinect-dk/body-sdk-setup)
  
Then, copy and paste all of the files ending in ".dll" from the Orbecc K4A-Wrapper (unzipped) -> bin folder to the Azure Kinect Body Tracking SDK -> tools folder (replace existing files if prompted).

<br>

<mark>If you want to edit the project within the Unity editor</mark>, you will need to purchase a seat of the aforementioned package for Unity and Kinect integration- [link is here](https://assetstore.unity.com/packages/tools/integration/azure-kinect-and-femto-bolt-examples-for-unity-149700?srsltid=AfmBOoqzGRhPG2Boq6QcPeNtv7ZGa7NPDeTuqi-MGf69PJ6naQxPJuK8). Proceed once you have purchased and downloaded this package.

1. Open the root "BotMania" folder in the Unity Editor. The project will probably have compilation errors (since it is still missing dependecies)- press "Ignore" if a warning message pops up. 

2. Now in Unity, navigate to Assets -> Import Package and import the file you have just purchased. A box will appear showing all of the assets that will be imported into the project. **IMPORTANT:** make sure that "Kinect Scripts" and "KinectDemos" is unchecked. The scripts are already included in this repository, and re-importing them will overwrite the necessary custom changes we have made to some of the scripts.

3. Download the [OrbeccFemtoWrapper package](https://rfilkov.com/wp-content/uploads/2024/08/OrbbecFemtoWrapper-v1.10.3.zip). Navigate again to Assets -> Import Package and import it. This should overwrite the project SDKs to make it compatible with the Orbecc Femto Bolt.

Installation is now complete!

<br>

If you run into any issues, try to open the Orbbec Viewer from step 2 of the previous downloads. This will help decipher if it is a camera/dependency issue or a Unity issue.

