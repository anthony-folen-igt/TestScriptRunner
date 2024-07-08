using System;
using System.Reflection;
using System.Windows.Forms;

namespace MicroSoftWord
{
	/// <summary>
	/// Summary description for MSWord.
	/// </summary>
	public class MSWord
	{
		public MSWord()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		public object OpenWordApp(object Visible)
		{					
			Type objClassType = Type.GetTypeFromProgID("Word.Application");
			object[] parameters;
			object MSWord;
			MSWord = Activator.CreateInstance(objClassType);

			parameters = new object[1];						
			parameters[0] = Visible;
			MSWord.GetType().InvokeMember("Visible",
				BindingFlags.SetProperty,
				null,
				MSWord,
				parameters);
			return MSWord;
		}

		public object OpenNewDoc(object wordAppObject, 
			object TemplateType_NormalIsDefault,
			object MakeAsATemplate_FalseIsDefault,
			object DocumentType_wdNewBlankDocumentIsDefault,
			object Visible_TrueIsDefault)
		{
			object docs;
			object reportDoc;
			object[] parameters;
			docs = wordAppObject.GetType().InvokeMember("Documents",
				BindingFlags.GetProperty,
				null,			
				wordAppObject,
				null);

			// Start a new document.
			parameters = new object[4];
			parameters[0] = TemplateType_NormalIsDefault;
			parameters[1] = MakeAsATemplate_FalseIsDefault;
			parameters[2] = DocumentType_wdNewBlankDocumentIsDefault;
			parameters[3] = Visible_TrueIsDefault;
			reportDoc = docs.GetType().InvokeMember("Add",
				BindingFlags.InvokeMethod,
				null,
				docs,
				parameters);	
	
			return reportDoc;
		}
		
		public object OpenDoc(object wordApp, 
			object FileName,
			object ConfirmConversions,
			object ReadOnly,
			object AddToRecentFiles,
			object PasswordDocument,
			object PasswordTemplate,
			object Revert,
			object WritePasswordDocument,
			object WritePasswordTemplate,
			object Format,
			object Encoding,
			object Visible,
			object OpenConflictDocument,
			object OpenAndRepair,
			object DocumentDirection)
		{
			object docs;
			object aDoc;
			object[] parameters;
			docs = wordApp.GetType().InvokeMember("Documents",
				BindingFlags.GetProperty,
				null,
				wordApp,
				null);
			parameters = new object[15];
			parameters[0] = FileName;
			parameters[1] = ConfirmConversions;
			parameters[2] = ReadOnly;
			parameters[3] = AddToRecentFiles;
			parameters[4] = PasswordDocument;
			parameters[5] = PasswordTemplate;
			parameters[6] = Revert;
			parameters[7] = WritePasswordDocument;
			parameters[8] = WritePasswordTemplate;
			parameters[9] = Format;
			parameters[10] = Encoding;
			parameters[11] = Visible;
			parameters[12] = OpenConflictDocument;
			parameters[13] = OpenAndRepair;
			parameters[14] = DocumentDirection;

			aDoc = docs.GetType().InvokeMember("Open",
				BindingFlags.InvokeMethod,	
				null,
				docs,
				parameters);

			aDoc.GetType().InvokeMember("Activate",
				BindingFlags.InvokeMethod,		
				null,
				aDoc,
				null);

			return aDoc;
		}

			public object GetAWordByIndex(object WordApp, object ActiveDocument, object WordIndex)
			{
				object Words;
				object aWord;
				object DocContent;
				object[] parameters;
				parameters = new object[1];

				DocContent = ActiveDocument.GetType().InvokeMember("Content",
					BindingFlags.GetProperty,
					null,
					ActiveDocument,
					null);

				Words = DocContent.GetType().InvokeMember("Words",
					BindingFlags.GetProperty,
					null,
					DocContent,
					null);

				parameters[0] = WordIndex;

				aWord = Words.GetType().InvokeMember("Item",
					BindingFlags.InvokeMethod,
					null,
					Words,
					parameters);

				aWord .GetType().InvokeMember("Select",
					BindingFlags.InvokeMethod,
					null,
					aWord ,
					null);

					return aWord;
			}

		public void CloseActiveDoc(object doc, 
			object SaveChange_wdDoNotSaveChanges_0_wdPromptToSaveChanges_minus2_wdSaveChanges_minus1,
			object OriginalFormat_wdOriginalDocumentFormat_1_wdPromptUser_2_wdWordDocument_0,
			object RouteDocument_truefalseOptional)
		{
			object[] parameters;

			parameters = new object[3];
			parameters[0] = SaveChange_wdDoNotSaveChanges_0_wdPromptToSaveChanges_minus2_wdSaveChanges_minus1;
			parameters[1] = OriginalFormat_wdOriginalDocumentFormat_1_wdPromptUser_2_wdWordDocument_0;
			parameters[2] = RouteDocument_truefalseOptional;

			doc.GetType().InvokeMember("Close",
				BindingFlags.InvokeMethod,
				null,
				doc,
				parameters);		
		}

		public void CloseWordApp(object wordApplication,
			object SaveChange_wdDoNotSaveChanges_0_wdPromptToSaveChanges_minus2_wdSaveChanges_minus1,
			object OriginalFormat_wdOriginalDocumentFormat_1_wdPromptUser_2_wdWordDocument_0,
			object RouteDocument_truefalseOptional)
		{
			object[] parameters;

			parameters = new object[3];
			parameters[0] = SaveChange_wdDoNotSaveChanges_0_wdPromptToSaveChanges_minus2_wdSaveChanges_minus1;
			parameters[1] = OriginalFormat_wdOriginalDocumentFormat_1_wdPromptUser_2_wdWordDocument_0;
			parameters[2] = RouteDocument_truefalseOptional;

			wordApplication.GetType().InvokeMember("Quit",
				BindingFlags.InvokeMethod,
				null,
				wordApplication,
				parameters);		
		}

		public void FindReplaceText(object FindThisText,
			object MatchCaseTrueFalse,
			object MatchWholeWordTrueFalse,
			object MatchWildcardsTrueFalse,
			object MatchSoundsLikeTrueFalse,
			object MatchAllWordFormsTrueFalse,
			object ForwardTrueFalse,
			object WrapTrueFalse,
			object FormatTrueFalse,
			object ReplaceWithThisText,
			object Instances_None0_One1_All2,
			object MatchKashidaTrueFalse,
			object MatchDiacriticsTrueFalse,
			object MatchAlefHamzaTrueFalse,
			object MatchControlTrueFalse,
			object doc)

		{
			object rangeDoc;
			object findObj;
			object[] parameters;

			rangeDoc = doc.GetType().InvokeMember("Content",
				BindingFlags.GetProperty,
				null,
				doc,
				null);

			findObj = rangeDoc.GetType().InvokeMember("Find",
				BindingFlags.GetProperty,
				null,
				rangeDoc,
				null);
			
			parameters = new object[15];						
			parameters[0] = FindThisText;
			parameters[1] = MatchCaseTrueFalse;
			parameters[2] = MatchWholeWordTrueFalse;
			parameters[3] = MatchWildcardsTrueFalse;
			parameters[4] = MatchSoundsLikeTrueFalse;
			parameters[5] = MatchAllWordFormsTrueFalse;
			parameters[6] = ForwardTrueFalse;
			parameters[7] = WrapTrueFalse;
			parameters[8] = FormatTrueFalse;
			parameters[9] = ReplaceWithThisText;
			parameters[10] = Instances_None0_One1_All2;//How much to replace
			parameters[11] = MatchKashidaTrueFalse;
			parameters[12] = MatchDiacriticsTrueFalse;
			parameters[13] = MatchAlefHamzaTrueFalse;
			parameters[14] = MatchControlTrueFalse;
			
			findObj.GetType().InvokeMember("Execute",
				BindingFlags.InvokeMethod,
				null,
				findObj,
				parameters);		
		}

		public void Home(object wordApplication)
		{			
			object[] parameters;
			object selectionObj;
			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);
			parameters = new object[2];
			parameters[0] = 6;
			parameters[1] = 0;
			selectionObj.GetType().InvokeMember("HomeKey",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);

		}

		public void End(object wordApplication)
		{			
			object[] parameters;
			object selectionObj;
			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);
			parameters = new object[2];
			parameters[0] = 6;
			parameters[1] = 0;
			selectionObj.GetType().InvokeMember("EndKey",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);
		}

		public void FontName(object wordApplication,
			object FontName)
		{
			object fontObj;
			object selectionObj;
			object[] parameters;

			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);

			fontObj = selectionObj.GetType().InvokeMember("Font",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);

			parameters = new object[1];
			parameters[0] = FontName;
			fontObj.GetType().InvokeMember("Name",
				BindingFlags.SetProperty,
				null,
				fontObj,
				parameters);
		}

		public void Bold(object wordApplication,
			object BoldTrueFalse)
		{
			object fontObj;
			object selectionObj;
			object[] parameters;

			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);

			fontObj = selectionObj.GetType().InvokeMember("Font",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);

			parameters = new object[1];
			parameters[0] = BoldTrueFalse;
			fontObj.GetType().InvokeMember("Bold",
				BindingFlags.SetProperty,
				null,
				fontObj,
				parameters);
		}

		public void FontSize(object wordApplication,
			object Size_stringNumber)
		{
			object fontObj;
			object selectionObj;
			object[] parameters;

			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);

			fontObj = selectionObj.GetType().InvokeMember("Font",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);

			parameters = new object[1];
			parameters[0] = Size_stringNumber;
			fontObj.GetType().InvokeMember("Size",
				BindingFlags.SetProperty,
				null,
				fontObj,
				parameters);
		}

		public void FontColor(object wordApplication,
			object color_constantNumber)
		{
			object fontObj;
			object selectionObj;
			object[] parameters;

			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);

			fontObj = selectionObj.GetType().InvokeMember("Font",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);

			parameters = new object[1];
			parameters[0] = color_constantNumber;
			fontObj.GetType().InvokeMember("Color",
				BindingFlags.SetProperty,
				null,
				fontObj,
				parameters);
		}

		public void TypeText(object WordApp, 
			object text)
		{
			object[] parameters;
			object selectionObj;
			selectionObj =  WordApp.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				WordApp,
				null);

			parameters = new object[1];
			parameters[0] = text;
			selectionObj.GetType().InvokeMember("TypeText",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);		
		}

		public object AddTable(object wordApplication, 
			object doc, 
			object NumberOfRows, 
			object NumberOfColumns, 
			object DefaultTableBehavior_DefaultIswdWord8TableBehavior,
			object AutoFitBehavior_0)
		{
			object selectionObj;
			object tables;
			object tableObj;
			object[] parameters;
			selectionObj = wordApplication.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApplication,
				null);

			tables = doc.GetType().InvokeMember("Tables",
				BindingFlags.GetProperty,
				null,
				doc,
				null);
			parameters = new object[5];
			parameters[0] = selectionObj.GetType().InvokeMember("Range",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);
			parameters[1] = NumberOfRows;
			parameters[2] = NumberOfColumns;
			parameters[3] = DefaultTableBehavior_DefaultIswdWord8TableBehavior;
			parameters[4] = AutoFitBehavior_0;
			tableObj = tables.GetType().InvokeMember("Add",
				BindingFlags.InvokeMethod,
				null,
				tables,
				parameters);

			return tableObj;
		}

		public void SaveDocAs(object activeDocObj, 
			object fileName,
			object FileFormat_WdFormatDocumentIsDefault,
			object LockComments_falseIsDefault,
			object Password_string,
			object AddToRecentFiles_trueIsDefault,
			object WritePassword_string,
			object ReadOnlyRecommended_falseIsDefault,
			object EmbedTrueTypeFounts_trueToSaveTrueTypeFontsWithDoc,
			object SaveNativePictureFormat_trueIsDefault,
			object SaveFormsData,
			object SaveAsAOCELetter_falseIsDefault,
			object Encoding_SystemCodePageIsDefault,
			object InsertLineBreaks_falseIsDefault,
			object AllowSubstitutions_falseIsDefault,
			object LineEnding_wdCRLF_IsDefault,
			object AddBiDiMarks_falseIsDefault)
		{
			object[] parameters;
			parameters = new object[16];
			parameters[0] = fileName;
			parameters[1] = FileFormat_WdFormatDocumentIsDefault;
			parameters[2] = LockComments_falseIsDefault;
			parameters[3] = Password_string;
			parameters[4] =AddToRecentFiles_trueIsDefault;
			parameters[5] = WritePassword_string;
			parameters[6] = ReadOnlyRecommended_falseIsDefault;
			parameters[7] = EmbedTrueTypeFounts_trueToSaveTrueTypeFontsWithDoc;
			parameters[8] = SaveNativePictureFormat_trueIsDefault;
			parameters[9] = SaveFormsData;
			parameters[10] = SaveAsAOCELetter_falseIsDefault;
			parameters[11] = Encoding_SystemCodePageIsDefault;
			parameters[12] = InsertLineBreaks_falseIsDefault;
			parameters[13] = AllowSubstitutions_falseIsDefault;
			parameters[14] = LineEnding_wdCRLF_IsDefault;
			parameters[15] = AddBiDiMarks_falseIsDefault;


			activeDocObj.GetType().InvokeMember("SaveAs",
				BindingFlags.InvokeMethod,
				null,
				activeDocObj,
				parameters);		
		}

		public void InsertParagraphsEndSelect(object doc, 
			int NumberOfParagraphs)
		{
			object rangeDoc;

			rangeDoc = doc.GetType().InvokeMember("Content",
				BindingFlags.GetProperty,
				null,
				doc,
				null);

			for(int x=0;
				x< NumberOfParagraphs;
				x++)
			{
				rangeDoc.GetType().InvokeMember("InsertParagraphAfter",
					BindingFlags.InvokeMethod,
					null,
					rangeDoc,
					null);
			}
		}

		public void InsertParagraphsHomeSelect(object doc, 
			int NumberOfParagraphs, 
			object wordApp)
		{
			object rangeDoc;
			object selectionObj;
			object[] parameters;

			rangeDoc = doc.GetType().InvokeMember("Content",
				BindingFlags.GetProperty,
				null,
				doc,
				null);

			for(int x=0;
				x< NumberOfParagraphs;
				x++)
			{
				rangeDoc.GetType().InvokeMember("InsertParagraphBefore",
					BindingFlags.InvokeMethod,
					null,
					rangeDoc,
					null);
			}
			
			selectionObj = wordApp.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApp,
				null);

			parameters = new object[3];
			parameters[0] = 4;//wdParagraph
			parameters[1] = NumberOfParagraphs;//Count
			parameters[2] = 0;//wdMove

			selectionObj.GetType().InvokeMember("MoveDown",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);
		}

		public void MoveDownXPara(object wordApp, 
			object activeDoc, 
			object ParagraphNumber)
		{
			object[] parameters;
			object paragraphs;
			object count = 0;
			object selectionObj;

			paragraphs = activeDoc.GetType().InvokeMember("Paragraphs",
				BindingFlags.GetProperty,
				null,
				activeDoc,
				null);

			count = paragraphs.GetType().InvokeMember("Count",
				BindingFlags.GetProperty,
				null,
				paragraphs,
				null);
			
			if((int)ParagraphNumber <= (int) count)
			{
				selectionObj = wordApp.GetType().InvokeMember("Selection",
					BindingFlags.GetProperty,
					null,
					wordApp,
					null);

				parameters = new object[3];
				parameters[0] = 4;//wdParagraph
				parameters[1] = ParagraphNumber;//Count
				parameters[2] = 0;//wdMove

				selectionObj.GetType().InvokeMember("MoveDown",
					BindingFlags.InvokeMethod,
					null,
					selectionObj,
					parameters);
			}
			else
			{
				MessageBox.Show("Your paragraph number is beyond the total number of paragraphs in this doc.",
					"Information",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);					
			}
		}
//Moves the selection down one line and places it at the end of the line.
		public object MoveDownXLines(object wordApp, 
			object activeDoc, 
			object NumberOfLines)
		{
			object[] parameters;
			object selectionObj;
			object unitsMoved;
			
			selectionObj = wordApp.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApp,
				null);

			parameters = new object[3];
			parameters[0] = 5;//wdLine
			parameters[1] = NumberOfLines;//Count
			parameters[2] = 0;//wdMove

			unitsMoved = selectionObj.GetType().InvokeMember("MoveDown",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);
			
			return unitsMoved;
		}

//Selects the whole line of the current selection.
		public object SelectCurrentLineGetText(object wordApp)
		{
			object selectionObj;
			object selectionObj2;
			string text;
			object Current_Range;
			
			selectionObj = wordApp.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApp,
				null);

			object[] parameters;
			parameters = new object[2];
			parameters[0] = 5;//wdLine
			parameters[1] = 1;//wdExtend

			//Move to the beginning of the line and extend the selection to the end of the line.
			selectionObj2 = selectionObj.GetType().InvokeMember("HomeKey",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);

			Current_Range = selectionObj.GetType().InvokeMember("Range",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);
			
			text = Current_Range.GetType().InvokeMember("Text",
				BindingFlags.GetProperty,
				null,
				Current_Range,
				null).ToString();
			
			return text;
		}

		public void SelectBeginningOfCurrentLine(object wordApp)
		{
			object selectionObj;
			object Text;
			
			selectionObj = wordApp.GetType().InvokeMember("Selection",
				BindingFlags.GetProperty,
				null,
				wordApp,
				null);

			object[] parameters;
			parameters = new object[2];
			parameters[0] = 5;//wdLine
			parameters[1] = 0;//wdMove

			//Move selection to the beginning of the line.
			selectionObj = selectionObj.GetType().InvokeMember("HomeKey",
				BindingFlags.InvokeMethod,
				null,
				selectionObj,
				parameters);

			Text = selectionObj.GetType().InvokeMember("Text",
				BindingFlags.GetProperty,
				null,
				selectionObj,
				null);
		}
	}
}
