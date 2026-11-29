# Gherkin Parser

## States and actions

1. Parsing Title
   - [ParseFeatureTitle] Checks if line has the structure "Feature: Name of the feature". 
     - Updates state to "Parsing Description".
   - ERROR
2. Parsing Description
   - [ParseTags] Checks if line has structure tags.
     - Updates state to "Parsing Tags"
   - [ParseBackground] Checks if line has Background Title
     - Updates state to "Parsing Background"
   - [ParseTest] Checks if line has Test Title
     - Updates state to "Parsing Test"
   - [ParseDescription] Adds line as is to description
3. Parsing Tags
  - [ParseTags] Checks if line has structure tags
    - Adds tags
  - [ParseBackground] Checks if line has Background Title
    - Updates state to "Parsing Background"
  - [ParseTest] Checks if line has Test Title
    - Update state to "Parsing Test"
  - ERROR
4. Parsing Background
  - [FinishParsing] Checks if line is empty
    - Updates state to "Idle"
  - [ParseTags] Checks if line has structure tags
    - Updates state to "Parsing Tags"
  - [ParseTest] Checks if line has Test Title
    - Update state to "Parsing Test"
  - [ParseStep(Given)] Checks if line has Given statement
    - Adds statement to Background statements
  - ERROR
5. Parsing Test
  - [FinishParsing] Checks if line is empty
    - Updates state to "Idle"
  - [ParseTags] Checks if line has structure tags
    - Updates state to "Parsing Tags"
  - [ParseTest] Checks if line has Test Title
    - Update state to "Parsing Test"
  - [ParseVerb(null)] Checks if line has Verb statement
    - Adds statement to test statements
  - ERROR
6. Idle
   - [IgnoreWhiteLine] Checks if line is empty
     - Ignores it
   - [ParseTags] Checks if line has structure tags
     - Updates state to "Parsing Tags"
   - [ParseTest] Checks if line has Test Title
     - Update state to "Parsing Test"
   - ERROR

Different Parsers:
- ParseFeatureTitle
- ParseDescription
- ParseTags
- ParseBackground
- FinishParsing
- ParseStep(Verb?)