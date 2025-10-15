using System;

public interface IFileHandler {
	string ReadFile(string path);
} 

public class TextFileHandler : IFileHandler {
	public string ReadFile(string path) {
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
