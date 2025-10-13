using System;

public static class FileHandler { 
	
	public static string ReadFile(string path) {
		string text = "";
		using (StreamReader reader = new StreamReader(path)) {
			string line;
			while ((line = reader.ReadLine()) != null) {
				text += line + "\n";
			}
		}
		return text;
	}
}
