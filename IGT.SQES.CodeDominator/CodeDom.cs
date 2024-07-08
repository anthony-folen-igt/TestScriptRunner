using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CSharp;

namespace IGT.SQES.CodeDominator
{
    public class CodeDomWrapper
    {

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;
        private CompilerResults _compilerResults = null;
        private string _compilerError = string.Empty;
        private string _compiledSource = string.Empty;
        private string _NamespaceName = string.Empty;
        private string _ClassName = string.Empty;
        private string _MethodName = string.Empty;
        private string _ReturnPropertyName = string.Empty;
        private string _scriptlet = string.Empty;

        static public string AssemblyDirectory
        {
            get
            {
                string codeBase = System.Reflection.Assembly.GetExecutingAssembly().CodeBase;
                UriBuilder uri = new UriBuilder(codeBase);
                string path = Uri.UnescapeDataString(uri.Path);
                return System.IO.Path.GetDirectoryName(path);
            }
        }

        public CodeDomWrapper(string NamespaceName, string ClassName, string MethodName, string ReturnPropertyName)
        {
            _NamespaceName = NamespaceName;
            _ClassName = ClassName;
            _MethodName = MethodName;
            _ReturnPropertyName = ReturnPropertyName;
        }

        public CodeDomWrapper(string NamespaceName, string ClassName, string MethodName, string ReturnPropertyName, string scriptlet, List<String> assemblies, List<String> namespaces)
        {
            _NamespaceName = NamespaceName;
            _ClassName = ClassName;
            _MethodName = MethodName;
            _ReturnPropertyName = ReturnPropertyName;
            _scriptlet = scriptlet;

            try
            {
                BuildClass(_NamespaceName, _ClassName, _MethodName, _ReturnPropertyName, _scriptlet, namespaces);
                CompileAssembly(assemblies);
            }
            catch (System.Exception sysEx)
            {
                _compilerError = sysEx.ToString();
            }
        }

        public string CompilerResult
        {
            get
            {
                if (_compilerResults != null && _compilerResults.CompiledAssembly != null)
                {
                    return _compilerResults.CompiledAssembly.ToString();
                }
                else
                {
                    //return "COMPILE ERROR";
                    return _compilerError;
                }
            }
        }

        public string CompiledSource
        {
            get
            {
                return _compiledSource;
            }
        }

        private ICodeCompiler CreateCompiler()
        {
            //Create an instance of the C# compiler   
            CodeDomProvider codeProvider = null;
            //codeProvider = new CSharpCodeProvider();
            codeProvider = new CSharpCodeProvider(new Dictionary<String, String> { { "CompilerVersion", "v4.0" } });
            ICodeCompiler compiler = codeProvider.CreateCompiler();

            return compiler;
        }

        /// <summary>
        /// Creawte parameters for compiling
        /// </summary>
        /// <returns></returns>
        private CompilerParameters CreateCompilerParameters()
        {
            return CreateCompilerParameters(null);
        }

        private CompilerParameters CreateCompilerParameters(List<String> references)
        {
            //add compiler parameters and assembly references
            CompilerParameters compilerParams = new CompilerParameters();
            compilerParams.CompilerOptions = "/target:library /optimize";
            compilerParams.GenerateExecutable = false;
            compilerParams.GenerateInMemory = true;
            compilerParams.IncludeDebugInformation = false;
         //   compilerParams.ReferencedAssemblies.Add(FullReference("mscorlib.dll"));
            compilerParams.ReferencedAssemblies.Add(FullReference("System.dll"));
            compilerParams.ReferencedAssemblies.Add(FullReference("System.Windows.Forms.dll"));
            compilerParams.ReferencedAssemblies.Add(FullReference("System.Xml.dll"));
            compilerParams.ReferencedAssemblies.Add(FullReference("System.Data.dll"));
            if (references != null)
            {
                foreach (string refAssembly in references)
                {
                    string refAssemplyPath = FullReference(refAssembly);
                    if (!refAssemplyPath.Contains(":"))
                    {
                        refAssemplyPath = AppDomain.CurrentDomain.BaseDirectory + refAssembly;
                    }

                    if (System.IO.File.Exists(refAssemplyPath))
                    {
                        compilerParams.ReferencedAssemblies.Add(refAssemplyPath);
                    }
                    else
                    {
                        throw new Exception("COMPILE ERROR: Missing reference file detected: " + refAssembly);
                    }
                }
            }

            return compilerParams;
        }

        /// <summary>
        /// Writes the output to the text box on the win form
        /// </summary>
        /// <param name="txt"></param>
        /// <param name="args"></param>
        private string WriteErrorLine(string refString, string errorText, params object[] args)
        {
            return refString + string.Format(errorText, args) + "\r\n";
        }

        /// <summary>
        /// Compiles the code from the code string
        /// </summary>
        /// <param name="compiler"></param>
        /// <param name="parms"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        private CompilerResults CompileCode(ICodeCompiler compiler, CompilerParameters parms, string source, out string detectedError)
        {
            detectedError = string.Empty;

            //actually compile the code
            CompilerResults rtnObject = null;
            CompilerResults results = compiler.CompileAssemblyFromSource(parms, source);


            //Do we have any compiler errors?
            if (results.Errors.Count > 0)
            {
                //get the scriptlet starting line number
                int count = 0, n = 0;
                while ((n = source.Substring(1, source.IndexOf(_scriptlet)).IndexOf("\r\n", n, StringComparison.InvariantCulture)) != -1)
                {
                    n += ("\r\n").Length;
                    ++count;
                }

                foreach (CompilerError error in results.Errors)
                {
                    detectedError = WriteErrorLine(detectedError, "COMPILE ERROR: " + error.ErrorNumber + " \"" + error.ErrorText + "\" at line:" + error.Line.ToString() + " (scriptlet line:" + (error.Line - count).ToString() + "), char:" + error.Column.ToString() + "");
                }
                rtnObject = null;
            }
            else
            {
                rtnObject = results;
            }

            return rtnObject;
        }


        /// <summary>
        /// Compiles the c# into an assembly if there are no syntax errors
        /// </summary>
        /// <returns></returns>
        public CompilerResults CompileAssembly()
        {
            return CompileAssembly(null);
        }
        public CompilerResults CompileAssembly(List<String> assemblies)
        {
            string detectedError;
            return CompileAssembly(assemblies, out detectedError);
        }
        public CompilerResults CompileAssembly(List<String> assemblies, out string detectedError)
        {
            // create a compiler
            ICodeCompiler compiler = CreateCompiler();
            // get all the compiler parameters
            CompilerParameters parms = CreateCompilerParameters(assemblies);
            // compile the code into an assembly
            string errorString = string.Empty;
            CompilerResults results = CompileCode(compiler, parms, _source.ToString(), out errorString);
            detectedError = errorString;
            if (errorString != string.Empty)
            {
                throw new System.Exception(errorString);
            }
            else
            {
                this._compilerResults = results;
                return results;
            }

        }


        /// <summary>
        /// Runs the Calculate method in our on-the-fly assembly
        /// </summary>
        /// <param name="results"></param>
        public string RunCode()
        {
            return RunCode(_NamespaceName, _ClassName, _MethodName, _compilerResults);
        }
        public string RunCode(CompilerResults results)
        {
            return RunCode(_NamespaceName, _ClassName, _MethodName, results);
        }
        public string RunCode(string NamespaceName, string ClassName, string MethodName, CompilerResults results)
        {
            string rtnString = string.Empty;
            Assembly executingAssembly = results.CompiledAssembly;
            try
            {
                //cant call the entry method if the assembly is null
                if (executingAssembly != null)
                {
                    string instanceName = NamespaceName + "." + ClassName;
                    object assemblyInstance = executingAssembly.CreateInstance(instanceName);
                    //Use reflection to call the static Main function

                    Module[] modules = executingAssembly.GetModules(false);
                    Type[] types = modules[0].GetTypes();

                    //loop through each class that was defined and look for the first occurrance of the entry point method
                    foreach (Type type in types)
                    {
                        MethodInfo[] mis = type.GetMethods();
                        foreach (MethodInfo mi in mis)
                        {
                            if (mi.Name == MethodName)
                            {
                                object result = mi.Invoke(assemblyInstance, null);
                                if (result != null)
                                {
                                    rtnString = result.ToString();
                                }
                                else
                                {
                                    rtnString = String.Empty;
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error:  An exception occurred while executing the script", ex);
                throw new System.Exception(("RUNTIME ERROR: " + ex.ToString()));
            }
            return rtnString;

        }


        private CodeMemberField FieldVariable(string fieldName, string typeName, MemberAttributes accessLevel)
        {
            CodeMemberField field = new CodeMemberField(typeName, fieldName);
            field.Attributes = accessLevel;
            return field;
        }
        private CodeMemberField FieldVariable(string fieldName, Type type, MemberAttributes accessLevel)
        {
            CodeMemberField field = new CodeMemberField(type, fieldName);
            field.Attributes = accessLevel;
            return field;
        }

        /// <summary>
        /// Very simplistic getter/setter properties
        /// </summary>
        /// <param name="propName"></param>
        /// <param name="internalName"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private CodeMemberProperty MakeProperty(string propertyName, string internalName, Type type)
        {
            CodeMemberProperty myProperty = new CodeMemberProperty();
            myProperty.Name = propertyName;
            myProperty.Comments.Add(new CodeCommentStatement(String.Format("The {0} property is the returned result", propertyName)));
            myProperty.Attributes = MemberAttributes.Public;
            myProperty.Type = new CodeTypeReference(type);
            myProperty.HasGet = true;
            myProperty.GetStatements.Add(
                new CodeMethodReturnStatement(
                    new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), internalName)));

            myProperty.HasSet = true;
            myProperty.SetStatements.Add(
                new CodeAssignStatement(
                    new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), internalName),
                    new CodePropertySetValueReferenceExpression()));

            return myProperty;
        }


        private StringBuilder _source = new StringBuilder();

        public void BuildClass(string scriptlet)
        {
            BuildClass(_NamespaceName, _ClassName, _MethodName, _ReturnPropertyName, scriptlet, null);
        }
        public void BuildClass(string scriptlet, List<String> namespaces)
        {
            BuildClass(_NamespaceName, _ClassName, _MethodName, _ReturnPropertyName, scriptlet, namespaces);
        }
        public void BuildClass(string NamespaceName, string ClassName, string MethodName, string ReturnPropertyName, string scriptlet, List<String> namespaces)
        {

            _NamespaceName = NamespaceName;
            _ClassName = ClassName;
            _MethodName = MethodName;
            _ReturnPropertyName = ReturnPropertyName;
            _scriptlet = scriptlet;

            scriptlet = "        try { \r\n\r\n" + scriptlet + "\r\n\r\n        } catch(System.Exception _dynSysEx) { \r\n        " + ReturnPropertyName.ToLower() + " = \"RUNTIME ERROR:\" + _dynSysEx.ToString(); \r\n        }\r\n";
            // need a string to put the code into
            
            _source = new StringBuilder();
            StringWriter sw = new StringWriter(_source);
            //Declare your provider and generator
            CSharpCodeProvider codeProvider = new CSharpCodeProvider();
            ICodeGenerator generator = codeProvider.CreateGenerator(sw);
            CodeGeneratorOptions codeOpts = new CodeGeneratorOptions();
            CodeNamespace myNamespace = new CodeNamespace(NamespaceName);
            myNamespace.Imports.Add(new CodeNamespaceImport("System"));
            myNamespace.Imports.Add(new CodeNamespaceImport("System.Windows.Forms"));
            myNamespace.Imports.Add(new CodeNamespaceImport("System.Xml"));
            myNamespace.Imports.Add(new CodeNamespaceImport("System.Data"));
            if (namespaces != null)
            {
                foreach (string refNamespace in namespaces)
                    myNamespace.Imports.Add(new CodeNamespaceImport(refNamespace));
            }

            //Build the class declaration and member variables 
            CodeTypeDeclaration classDeclaration = new CodeTypeDeclaration();
            classDeclaration.IsClass = true;
            classDeclaration.Name = ClassName;
            classDeclaration.Attributes = MemberAttributes.Public;
            classDeclaration.Members.Add(FieldVariable(ReturnPropertyName.ToLower(), typeof(string), MemberAttributes.Private));
            //default constructor
            CodeConstructor defaultConstructor = new CodeConstructor();
            defaultConstructor.Attributes = MemberAttributes.Public;
            defaultConstructor.Comments.Add(new CodeCommentStatement("Default Constructor for class", true));
            defaultConstructor.Statements.Add(new CodeSnippetStatement("//TODO: implement default constructor"));
            classDeclaration.Members.Add(defaultConstructor);

            //property
            classDeclaration.Members.Add(this.MakeProperty(UppercaseFirst(ReturnPropertyName.ToLower()), ReturnPropertyName.ToLower(), typeof(string)));

            //Our Calculate Method
            CodeMemberMethod myMethod = new CodeMemberMethod();
            myMethod.Name = MethodName;
            myMethod.ReturnType = new CodeTypeReference(typeof(string));
            myMethod.Comments.Add(new CodeCommentStatement("Execute a scriptlet", true));
            myMethod.Attributes = MemberAttributes.Public;
            myMethod.Statements.Add(new CodeSnippetStatement(scriptlet));
            myMethod.Statements.Add(
            new CodeMethodReturnStatement(new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), UppercaseFirst(ReturnPropertyName.ToLower()))));
            classDeclaration.Members.Add(myMethod);

            //write code
            myNamespace.Types.Add(classDeclaration);
            generator.GenerateCodeFromNamespace(myNamespace, sw, codeOpts);
            _compiledSource = sw.ToString();
            sw.Flush();
            sw.Close();



        }

        private string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            char[] a = s.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }


        public static string FullReference(string relativeReference)
        {
            // First, get the path for this executing assembly.
            Assembly a = Assembly.GetExecutingAssembly();
            string path = Path.GetDirectoryName(a.Location);

            // if the file exists in this Path - prepend the path
            string fullReference = Path.Combine(path, relativeReference);
            if (File.Exists(fullReference))
                return fullReference;
            else
            {
                // Strip off any trailing ".dll" if present.
                if (string.Compare(relativeReference.Substring(relativeReference.Length - 4), ".dll", true) == 0)
                    fullReference = relativeReference.Substring(0, relativeReference.Length - 4);
                else
                    fullReference = relativeReference;

                // See if the required assembly is already present in our current AppDomain
                foreach (Assembly currAssembly in
                AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (string.Compare(currAssembly.GetName().Name, fullReference,
                    true) == 0)
                    {
                        // Found it, return the location as the full reference.
                        return currAssembly.Location;
                    }
                }

                // The assembly isn't present in our current application, so attempt to
                // load it from the GAC, using the partial name.
                try
                {
                    Assembly tempAssembly =
                    Assembly.LoadWithPartialName(fullReference);
                    return tempAssembly.Location;
                }
                catch
                {
                    // If we cannot load or otherwise access the assembly from the GAC then just
                    // return the relative reference and hope for the best.
                    return relativeReference;
                }
            }
        }
    }
}
