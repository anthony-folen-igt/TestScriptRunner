using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;



namespace IGT.SQES.CodeDominator
{
    public class ScriptExecuter
	{

        public string CompiledSource { get; set; }
        public string Execute(string scriptlet)
        {
            CodeDomWrapper myCodeDom = null;
            try
            {


                System.Collections.Specialized.StringCollection referencedAssemblies;
                System.Collections.Specialized.StringCollection namespaceImports;
                string namespaceName = string.Empty;
                string className = string.Empty;
                string methodName = string.Empty;
                string returnPropertyName = string.Empty;


                referencedAssemblies = Properties.Settings.Default.ReferencedAssemblies;
                namespaceImports = Properties.Settings.Default.NamespaceImports;
                namespaceName = Properties.Settings.Default.NamespaceName;
                className = Properties.Settings.Default.ClassName;
                methodName = Properties.Settings.Default.MethodName;
                returnPropertyName = Properties.Settings.Default.ReturnPropertyName;

                Properties.Settings.Default.Reload();

                List<String> ReferencedAssemblies = new List<string>();
                foreach (string thisReference in referencedAssemblies)
                {
                    ReferencedAssemblies.Add(thisReference);
                }

                List<String> NamespaceImports = new List<string>();
                foreach (string thisNamespaceImport in namespaceImports)
                {
                    NamespaceImports.Add(thisNamespaceImport);
                }

                // build the class using codedom
                myCodeDom = new CodeDomWrapper(namespaceName, className, methodName, returnPropertyName, scriptlet, ReferencedAssemblies, NamespaceImports);
                
                // compile the class into an in-memory assembly.
                // if it doesn't compile, show errors in the window
                string results = myCodeDom.CompilerResult;
                CompiledSource = myCodeDom.CompiledSource;

                // if the code compiled okay,
                // run the code using the new assembly (which is inside the results)
                if (!results.ToUpper().Contains("ERROR"))
                {
                    // run the evaluation function
                    return myCodeDom.RunCode();
                }
                else
                {
                    return "COMPILE ERROR:" + results;
                }
            }
            catch (Exception sysEx)
            {
                if (myCodeDom != null)
                    CompiledSource = myCodeDom.CompiledSource;

                return sysEx.Message;
            }

        }

        private object GetAppSetting(Configuration config, string key)
        {
            KeyValueConfigurationElement element = config.AppSettings.Settings[key];
            if (element != null)
            {
                string value = element.Value;
                if (!string.IsNullOrEmpty(value))
                    return value;
            }
            return string.Empty;
        }
    }
}
