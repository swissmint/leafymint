using System.Collections.Generic;   
using System;
using System.Text;   
using GetStartedApp.Models;

namespace GetStartedApp.Models;

public class Model : ModelFiles
{
    // Field example
    public string MainCssFile = "";
    public Dictionary<string, string> CssDefine = new();
    public Dictionary<string, Dictionary<string, string>> MainCssDictionary = new();


    public void AddChangeAttributes(string tag, string attribute, string value){ 
        // button { color:  #6474ff; background-color: #f13030}
        // "button": {"color": " #6474ff", "background-color": "#f13030"}
        //  python
        /*
        *  MainCssDictionary[tag][attribute] = value
        */
        if (!MainCssDictionary.ContainsKey(tag)){
            MainCssDictionary[tag] = new Dictionary<string, string>();
        }
         MainCssDictionary[tag][attribute] = value;
    }

    public void AddAllTagsAndAttributes(){
        var big_text = new StringBuilder();
        foreach (var (key, value) in MainCssDictionary){
            big_text.Append(key).Append(" {\n");
            foreach(var (key_two, value_two) in value){
                big_text.Append(key_two).Append(": ").Append(value_two).Append(";\n" );
            }
            big_text.Append("}\n\n");
            Console.WriteLine(big_text.ToString());
        }
        MainCssFile = big_text.ToString();
        Console.WriteLine(MainCssFile);
    }
}

