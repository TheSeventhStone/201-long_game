using System.Text.Json;

namespace _201_long_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PHASE 1: get player name from stdin   
            Console.Write("Enter player name: ");
            string playerName = Console.ReadLine();
            //PHASE 2: call userRef function - get the text as a dictionary, put name in as key
            Dictionary<string, int> highScores = userRef(playerName);
            int playerScore = 0;
            //PHASE 3: if in dict, set score to old player score
            if (highScores.ContainsKey(playerName)) {
                playerScore = highScores[playerName];
            }
            //PHASE 4: while (keypress != enter key) increment score
            bool enterPress = false;
            while (!enterPress) {
                if (Console.ReadKey().Key != ConsoleKey.Enter)
                {
                    playerScore++;
                }
                else {
                    enterPress = true;
                }
            }
            //PHASE 5a: call userSave on name and score, push back to the file (rewrite)
            userSave(playerName, playerScore, highScores);
            //PHASE 5b: print player name and score, end of game
            Console.WriteLine($"\n\n\n{playerName}: {playerScore}");
            Console.WriteLine("GAME OVER");
        }
        //gets file JSON data, converts back to dictionary
        public static Dictionary<string, int> userRef(string name) {
            StreamReader playerRead = new StreamReader("save_data.txt");
            string fileData = playerRead.ReadToEnd();
            Dictionary<string, int> playerData = JsonSerializer.Deserialize<Dictionary<string, int>>(fileData);
            playerRead.Close();
            return playerData;
        }
        //adds key,value to dictionary, parses into JSON, writes to file
        public static void userSave(string playerName, int playerScore, Dictionary<string,int> dBase) {
            dBase[playerName] = playerScore;
            string jsonData = JsonSerializer.Serialize(dBase);
            StreamWriter playerWrite = new StreamWriter("save_data.txt", false);
            playerWrite.Write(jsonData);
            playerWrite.Close();
        }
    }
}
