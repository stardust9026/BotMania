using UnityEngine;
using System.IO.Ports;
using System.IO;
using System.Threading;
using System;
using UnityEngine.Analytics;





public class SerialCommunication : MonoBehaviour
{
	public static SerialCommunication Instance { get; private set; }
    
	//COM3 port -> arduino connected via USB, COM4 port -> arduino connected via bluetooth
    SerialPort arduinoPort;
	public bool rocketConnected = true;
	private bool portFound = false;
	public string port;
	Thread readThread;

	//message format <FUNCTION><VALUE><PORT>
	private string commandFormat = "<{0}><{1}><{2}>";

	//FUNCTION DEFINITIONS 
	private const string RESET = "0"; 
	private const string SETLED = "1"; 
	private const string SETACT = "2"; 
	private const string IDLE = "3"; 


    private void Awake()
    {
		DontDestroyOnLoad(this.gameObject);
        if (Instance != null & Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {	
        
		
		//if physical rocket setting has not been turned off, attempt to open connection
		if(rocketConnected){
			rocketConnected = OpenConnection();
			//Debug.Log("rocket connected: " + rocketConnected);

			//Reset();

			//Task.Run(() => OpenConnection());

			//loop through com ports and search for arduino
			//once found, close connection, set comFound to true
			//back in main process reopen the com port and set rocketconnected to true (in Update function)
			//set comFound back to false

			//Invoke("StartIdle", 2f);
		
		}
       
    }

    public void ResetArduino(bool endGame=false)

    {
		string gameStatus = endGame ? "close" : "open";
		Debug.Log("game status: " + gameStatus);
		if (rocketConnected){
			try {
				arduinoPort.Write(string.Format(commandFormat, RESET, gameStatus, RESET));
			}
			catch (IOException){};
			
		}
        
    }


    //status: ON or OFF
	//will need to add LED PIN bottom or top
    public void SetLED(float red, float green, float blue, int index=-1){
		//subtracting 30 bc there is a slight difference between colors in unity and colors in LEDs
		int r = (int)(red * 255) - 30;
		int g = (int)(green * 255) - 30;
		int b = (int)(blue * 255 - 30);


		string rgbval = $"{r.ToString().PadLeft(3,'0')}_{g.ToString().PadLeft(3,'0')}_{b.ToString().PadLeft(3,'0')}_";
		Debug.Log("sending color: " + rgbval);
		if (rocketConnected){			
			string command = string.Format(commandFormat, SETLED, rgbval, index);
			try{
				arduinoPort.Write(command);
			}
			catch(IOException){};
			
		}


    }


	//TODO: Implement actuator extending or retracting
	public void SetActuator(string status){
		if (rocketConnected){
			try{
				arduinoPort.Write(string.Format(commandFormat, SETACT, status, RESET));
				Debug.Log("Extending or retracting actuator");			
			}
			catch (IOException){};

		}

	}

	//TODO: Implement Matrix panel animations 
	public void Rumble(){
		Debug.Log("Make rocket rumble");
	}

    //Connect to Arduino
    public bool OpenConnection() 
	{

		foreach (string port in SerialPort.GetPortNames()){

			//com1 is general communication port, it will allow sending messages but it is not the correct device
			if (port == "COM1"){
				continue;
			}
			
			
			arduinoPort = new SerialPort(port, 9600);
			Debug.Log("testing com port: " + port);
			
			if (arduinoPort.IsOpen) 
				{
					arduinoPort.Close();
					Debug.Log("closing open port");
				}
			
			else 
				{
				try{
						Debug.Log("opening on " + port);
						arduinoPort.Open();  // opens the connection
						arduinoPort.DtrEnable = true;
						// readThread = new Thread(ReadData);
						// readThread.Start();
						
					}
						
				catch (IOException e){
						Debug.Log("Could not open connection due to error " + e);
						continue;
					}
					
				Debug.Log("sending command to port " + port);
				arduinoPort.ReadTimeout = 100;  // sets the timeout value before reporting error
				//Invoke("StartIdle", 2f);
				
				
				try{
					ResetArduino();
				}
				catch (TimeoutException){
					continue;
				}
				
				
				print("arduino found! rocket connected on port " + port);
				Invoke("StartIdle", 2f);	
				return true;

				}

		}

		Debug.Log("Failed to connect to arduino");
		return false;
	
	}

	public void StartIdle(){
		Debug.Log("starting idle sequence");
		string command = string.Format(commandFormat, IDLE, RESET, RESET);
		try{
			arduinoPort.Write(command);	
		}
		catch (IOException){};
			

		//string response = arduinoPort.ReadLine();
		//Debug.Log(response);
	}
    
	void ReadData()
    {
		while(rocketConnected){
			Debug.Log("Port Open: " + arduinoPort.IsOpen + " Bytes to read: " + arduinoPort.BytesToRead);
			string message = arduinoPort.ReadLine();
			Debug.Log("Message received from Arduino: " + message);

		}


    }
	
	void OnApplicationQuit() 
	{
		
		//Debug.Log("rocket connected: " + rocketConnected);
		ResetArduino(true);
		arduinoPort.Close();
	}





}



