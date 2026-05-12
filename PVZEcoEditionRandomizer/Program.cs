using System.Collections.Generic;
using System.IO;

public class ZombieData(string name, int id, double value, bool is_water_focused = false)
{
    public string name = name;
    public int id = id;
    public int value = (int)Math.Floor(value*10);
    public bool is_water_focused = is_water_focused;
}

public class ZombieSpawn(ZombieData zombie_type, int map_id = 0)
{
    public ZombieData zombie_type = zombie_type;
    public int map = map_id;
}

public class MainMain
{
    static string export_loc = "%appdata%\\..\\LocalLow\\WldGame\\植物大战僵尸生态版\\mylevels\\";
    static char[] keyChars = new char[11]
    {
        's', 'm', 'a', 'r', 't', 'f', 'a', 'l', 'c', 'o',
        'n'
    };
    static ZombieData[] zombie_chars = new ZombieData[]
    {
        new ZombieData("Zombie", 1, 1),
        new ZombieData("Conehead", 2, 2),
        new ZombieData("Buckethead", 3, 4),
        new ZombieData("Screendoor", 4, 3),
        new ZombieData("ConeDoor", 5, 3.5),
        new ZombieData("BucketDoor", 6, 5),
        new ZombieData("Polevault", 7, 2.5),
        new ZombieData("Newspaper", 8, 3.2),
        new ZombieData("Football", 9, 6),
        new ZombieData("BlackFootball", 10, 10),
        new ZombieData("Zomboni", 11, 6),
        new ZombieData("Jackbox", 12, 4.3),
        new ZombieData("Balloon", 13, 4),
        new ZombieData("Digger", 14, 4.2),
        new ZombieData("Pogo", 15, 4.4),
        new ZombieData("Bungi", 16, 6),
        new ZombieData("Catapault", 17, 4),
        new ZombieData("Garg", 18, 8.5),
        new ZombieData("HelmetGarg", 19, 17),
        new ZombieData("RedGarg", 20, 16),
        new ZombieData("RedHelmetGarg", 21, 24),
        new ZombieData("InjuredGarg", 22, 4),
        new ZombieData("Imp", 23, 0.3),
        new ZombieData("Ladder", 24, 4.3),
        new ZombieData("Yeti", 25, 10),
        new ZombieData("SwampNormal", 26, 1.1),
        new ZombieData("SwampStool", 27, 2),
        new ZombieData("SwampBucket", 28, 4),
        new ZombieData("SwampDoor", 29, 2.8),
        new ZombieData("SwampStoolDoor", 30, 3.8),
        new ZombieData("SwampBucketDoor", 31, 5.8),
        new ZombieData("Ghost", 32, 7),
        new ZombieData("Croc", 40, 3.5),
        new ZombieData("SwampGarg", 41, 13.5),
        new ZombieData("CroclessSwampGarg", 42, 12),
        new ZombieData("BlueSwampGarg", 43, 20),
        new ZombieData("CroclessBlueSwampGarg", 44, 18),
        new ZombieData("Jackson", 45, 5.7),
        new ZombieData("Snorkle", 49, 1.5, is_water_focused: true),
        new ZombieData("HelmetSnorkle", 50, 5.5, is_water_focused: true),
        new ZombieData("DolphinRider", 51, 3.3, is_water_focused: true),
        new ZombieData("TubeZombie", 57, 1.2, is_water_focused: true),
        new ZombieData("TubeConeZombie", 58, 2.2, is_water_focused: true),
        new ZombieData("TubeBucketZombie", 59, 4.2, is_water_focused: true),
        new ZombieData("TubeDoorZombie", 60, 3.2, is_water_focused: true),
        new ZombieData("TubeConeDoorZombie", 61, 3.7, is_water_focused: true),
        new ZombieData("TubeBucketDoorZombie", 62, 5.2, is_water_focused: true),
        new ZombieData("PeaZombie", 63, 2.4),
        new ZombieData("SnowPeaZombie", 64, 5.4),
        new ZombieData("RepeaterZombie", 65, 4.4),
        new ZombieData("GatlingZombie", 66, 6.3),
        new ZombieData("TorchwoodZombie", 67, 5.1),
        new ZombieData("WallnutZombie", 68, 5),
        new ZombieData("TallnutZombie", 69, 10),
        new ZombieData("HypnoZombie", 70, 7.6),
        new ZombieData("IceShroomZombie", 71, 10),
        new ZombieData("DoomZombie", 72, 25),
        new ZombieData("JalapenoZombie", 73, 18),
        new ZombieData("SquashZombie", 74, 7.6),
        new ZombieData("SnowRepeaterZombie", 75, 8.3),
        new ZombieData("FumeZombie", 76, 7.8),
        new ZombieData("GloomZombie", 77, 8.8),
        new ZombieData("StarZombie", 78, 6.9),
        new ZombieData("SunZombie", 79, 6),
        new ZombieData("BloverZombie", 80, 7.2),
        new ZombieData("UmbrellaZombie", 81, 4.7),
        new ZombieData("CabbageZombie", 82, 3.6),
        new ZombieData("CornpultZombie", 83, 5.6),
        new ZombieData("MelonZombie", 84, 10.6),
        new ZombieData("WinterMelonZombie", 85, 13.6),
        new ZombieData("RoadRollerZombie", 86, 8),
        new ZombieData("StarvedZombie", 87, 6),
        new ZombieData("RockCatapaultZombie", 88, 6.6),
        new ZombieData("HeavyBungiZombie", 89, 10),
        new ZombieData("SlimeZombie", 90, 8),
    };
    public static void Main()
    {
        int offset = 1;
        int rand = 0;

        Console.WriteLine("Enter Difficulty Multiplier (Must be more than 0, and 1 is default): ");
        int diff_mult = -1;

        while ((!int.TryParse(Console.ReadLine(), out diff_mult)) || diff_mult < 1)
        {
            Console.WriteLine("Not a valid full number! Try again: ");
        }

        Console.WriteLine("Enter Flag Count (Must be more than 0, and 2 is default): ");
        int flag_count = -1;

        while ((!int.TryParse(Console.ReadLine(), out flag_count)) || flag_count < 1)
        {
            Console.WriteLine("Not a valid full number! Try again: ");
        }

        Console.WriteLine("Enter Wave Count inbetween Flags (Must not be negative, and 3 is default): ");
        int waves_per_flag = -1;

        while ((!int.TryParse(Console.ReadLine(), out waves_per_flag)) || waves_per_flag < 0)
        {
            Console.WriteLine("Not a valid full number! Try again: ");
        }

        int points_to_spend = 0;
        int points_increase_per_wave = 20 * diff_mult;
        int points_per_wave = (10 * diff_mult) - points_increase_per_wave;

        List<ZombieSpawn> zombie_spawns = new List<ZombieSpawn>();
        string zombie_spawns_string = "";
        List<int> zombie_wave_numbers = new List<int>();
        string zombie_wave_numbers_string = "";
        List<int> bigwave_numbers = new List<int>();
        string bigwave_numbers_string = "";
        string lawn_tiles_string = "";
        int[,] lawn_tiles = new int[5,9]
        {
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        };
        rand = Random.Shared.Next(0, 2 + offset);
        if (rand == 1)
        {
            lawn_tiles = new int[5, 9]
            {
                { 3, 3, 3, 3, 3, 3, 3, 3, 3 },
                { 3, 3, 3, 3, 3, 3, 3, 3, 3 },
                { 3, 3, 3, 3, 3, 3, 3, 3, 3 },
                { 3, 3, 3, 3, 3, 3, 3, 3, 3 },
                { 3, 3, 3, 3, 3, 3, 3, 3, 3 }
            };
        }
        else if (rand == 2)
        {
            lawn_tiles = new int[5, 9]
            {
                { 1, 1, 1, 1, 1, 1, 3, 3, 3 },
                { 1, 1, 1, 3, 3, 3, 3, 3, 3 },
                { 1, 1, 1, 3, 3, 3, 3, 3, 3 },
                { 1, 1, 1, 3, 3, 3, 3, 3, 3 },
                { 1, 1, 1, 1, 1, 1, 3, 3, 3 }
            };
        }
        rand = Random.Shared.Next(0, 3 + offset);
        if (rand == 1)
        {
            lawn_tiles[2 - offset, 1 - offset] = 2;
            lawn_tiles[2 - offset, 2 - offset] = 2;
            lawn_tiles[2 - offset, 3 - offset] = 2;
            lawn_tiles[3 - offset, 1 - offset] = 2;
            lawn_tiles[3 - offset, 2 - offset] = 2;
            lawn_tiles[3 - offset, 3 - offset] = 2;
            lawn_tiles[4 - offset, 1 - offset] = 2;
            lawn_tiles[4 - offset, 2 - offset] = 2;
            lawn_tiles[4 - offset, 3 - offset] = 2;
        }
        else if (rand == 2)
        {
            lawn_tiles[3 - offset, 1 - offset] = 2;
            lawn_tiles[3 - offset, 2 - offset] = 2;
            lawn_tiles[3 - offset, 3 - offset] = 2;
            lawn_tiles[3 - offset, 4 - offset] = 2;
            lawn_tiles[3 - offset, 5 - offset] = 2;
            lawn_tiles[3 - offset, 6 - offset] = 2;
            lawn_tiles[3 - offset, 7 - offset] = 2;
            lawn_tiles[3 - offset, 8 - offset] = 2;
            lawn_tiles[3 - offset, 9 - offset] = 2;
        }
        else if (rand == 3)
        {
            lawn_tiles[1 - offset, 4 - offset] = 2;
            lawn_tiles[2 - offset, 4 - offset] = 2;
            lawn_tiles[3 - offset, 4 - offset] = 2;
            lawn_tiles[4 - offset, 4 - offset] = 2;
            lawn_tiles[5 - offset, 4 - offset] = 2;
            lawn_tiles[1 - offset, 3 - offset] = 2;
            lawn_tiles[2 - offset, 3 - offset] = 2;
            lawn_tiles[3 - offset, 3 - offset] = 2;
            lawn_tiles[4 - offset, 3 - offset] = 2;
            lawn_tiles[5 - offset, 3 - offset] = 2;
        }

        int water_count = 0;
        foreach (var item in lawn_tiles)
        {
            if (item == 2)
            {
                water_count++;
            }
        }
        bool has_significant_water = false;
        if (water_count > 6)
        {
            has_significant_water = true;
        }

        bool reached_final_flag = false;

        int current_wave = 0;
        int current_flag = 0;

        while (!reached_final_flag)
        {
            bool is_final_flag = false;
            current_wave++;
            zombie_wave_numbers.Add(0);
            points_per_wave += points_increase_per_wave;
            if (current_wave >= waves_per_flag)
            {
                current_wave = 0;
                current_flag++;
                if (current_flag >= flag_count)
                {
                    reached_final_flag = true;
                    is_final_flag = true;
                }
                else
                {
                    bigwave_numbers.Add(current_wave + (current_flag * waves_per_flag) - 1);
                }
            }

            points_to_spend += points_per_wave;
            if (is_final_flag)
            {
                points_to_spend += (int)MathF.Floor(points_per_wave);
            }

            while (points_to_spend > 9)
            {
                List<ZombieData> valid_zombies = new List<ZombieData>();

                foreach (var item in zombie_chars)
                {
                    if ((!item.is_water_focused) || has_significant_water)
                    {
                        if (item.value <= points_to_spend)
                        {
                            valid_zombies.Add(item);
                        }
                    }
                }
                ZombieData picked_zombie = valid_zombies[Random.Shared.Next(valid_zombies.Count)];

                points_to_spend -= picked_zombie.value;

                zombie_spawns.Add(new ZombieSpawn(picked_zombie, 0));

                zombie_wave_numbers[current_wave + (current_flag * waves_per_flag) - 1] += 1;
            }
        }

        foreach (var tile in lawn_tiles)
        {
            lawn_tiles_string += tile.ToString() + ", ";
        }
        lawn_tiles_string = lawn_tiles_string.Remove(lawn_tiles_string.Length - 2);
        foreach (var z in zombie_spawns)
        {
            zombie_spawns_string += "{\"MapId\":" + z.map + ",\"Point\":{\"x\":0,\"y\":0},\"Type\":" + z.zombie_type.id.ToString() + ",\"SType\":1}" + ", ";
        }
        zombie_spawns_string = zombie_spawns_string.Remove(zombie_spawns_string.Length - 2);
        foreach (var tile in zombie_wave_numbers)
        {
            zombie_wave_numbers_string += tile.ToString() + ", ";
        }
        zombie_wave_numbers_string = zombie_wave_numbers_string.Remove(zombie_wave_numbers_string.Length - 2);
        if (bigwave_numbers_string.Length > 0)
        {
            foreach (var tile in bigwave_numbers)
            {
                bigwave_numbers_string += tile.ToString() + ", ";
            }
            bigwave_numbers_string = bigwave_numbers_string.Remove(bigwave_numbers_string.Length - 2);
        }
        Console.WriteLine(lawn_tiles_string);
        string rando_json = "{\"VersionCode\":\"0.7.1\",\"IsOverLock\":true,\"LvName\":\"Randomized\",\"LvBrief\":\"\",\"lVType\":0,\"series\":3,\"mapTypes\":[8],\"customMaps\":[{\"VersionCode\":\"0.7.1\",\"MapName\":\"random_lawn\",\"MapBrief\":\"\",\"mapType\":8,\"VerticalNum\":5,\"HorizontalNum\":9,\"HouseType\":1,\"FenceType\":1,\"FenceBackType\":1,\"tileTypes\":["+ lawn_tiles_string + "]}],\"shovelEnable\":true,\"plantGloveEnable\":false,\"zombieGloveEnable\":false,\"StartTime\":"+Random.Shared.Next(0,1440).ToString()+",\"NormalSun\":100,\"NormalMoon\":0,\"PrepareTime\":10,\"SunUpperLimit\":10000,\"lVSpStates\":[],\"enablePlantCard\":true,\"enableZombieCard\":false,\"startCardNoCd\":false,\"banMultiAddCard\":true,\"banSunPlant\":false,\"banDefensePlant\":false,\"banBombPlant\":false,\"CardNumLimit\":-1,\"banCards\":[],\"customCards\":[],\"weathers\":[],\"BigWaveId\":["+ bigwave_numbers_string + "],\"WaveLength\":["+zombie_wave_numbers_string+"],\"spawnSaves\":["+zombie_spawns_string+"],\"vaseRowDisorder\":[false],\"vaseLineDisorder\":[false],\"plantVaseNum\":[2],\"zombieVaseNum\":[2],\"stripRows\":[-1],\"mapDataSaves\":[{\"Craters\":[],\"GraveStones\":[],\"Ladders\":[],\"Vases\":[],\"Plants\":[]}]}";
        StreamWriter streamWriter = new StreamWriter(Environment.ExpandEnvironmentVariables(export_loc) + "rando.olv");
        streamWriter.Write(Encrypt(rando_json));
        streamWriter.Close();
        streamWriter = new StreamWriter(Directory.GetCurrentDirectory()+"\\rando_decrypted.txt");
        streamWriter.Write(rando_json);
        streamWriter.Close();

        /*
        StreamReader streamReader = new StreamReader("C:\\Users\\draco\\Documents\\PVZ Eco Edition Randomzier\\to_decode.clv");
        string json = Encrypt(streamReader.ReadToEnd());
        streamReader.Close();

        streamWriter = new StreamWriter("C:\\Users\\draco\\Documents\\PVZ Eco Edition Randomzier\\decoded.txt");
        streamWriter.Write(json);
        streamWriter.Close();
        */
    }

    public static string Encrypt(string data)
    {
        char[] array = data.ToCharArray();
        for (int i = 0; i < array.Length; i++)
        {
            char num = array[i];
            char c = keyChars[i % keyChars.Length];
            char c2 = (char)(num ^ c);
            array[i] = c2;
        }
        return new string(array);
    }
}