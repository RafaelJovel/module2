Prompt (what we're asking of our assistant): Read @/prompts/1-web-api-specs.md and follow the instructions at the top of the file.
Tool (our AI assistant): Cline
Mode (plan, act, etc.): Plan
Context (clean, from previous, etc.): Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input (file added to the prompt): prompts/1-web-api-specs.md
Output (file that contains the response): prompts/2-web-api-prompt.md
Cost (total cost of the full run): $0.0462 + $0.0300 = $0.0762
Reflections (narrative assessments of the response): It is amazing how deelply and quickly it adapts to the instructions. It is quicker and more thorough that I thought it would be. Absolutely amazing. I forgot to add, it failed to use Claude 3.7 Sonnet... Came back with 404. Used Claude 4.5 Sonnet.


Prompt: Read @/prompts/2-web-api-prompt.md and follow the instructions at the top of the file.
Mode: Plan
Context: Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input: prompts/2-web-api-prompt.md
Output: prompts/3-web-api-plan.md
Cost (total cost of the full run): $0.0448 + $0.0730 = $0.1178
Reflections (narrative assessments of the response): It is WAY quicker and cheaper than having a senior dev do this by hand. The prompting creation aside. THis just x100 the output. The instructions have to be clear. The LLM is THOROUGH. Many senior devs would NOT be asking the quetsions the LLM is posing until it came up during implementation. e.g the section on quetsions before executing. Really excellent.



Prompt: Please create a Config API Service in the config-service folder, according to the Implementation Plan defined in @/prompts/3-create-web-api-plan.md
Mode: Act
Context: Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input: prompts/3-web-api-plan.md
Output: config-service/
Reflections (narrative assessments of the response): It is WAY quicker and cheaper than having a senior dev do this by hand. 
I am not sure I like the way it created the DTOs for success and error responses. I am not sure what I would have done, I feel there is a smell there. I was also not liking it using inline SQL... Then i remembered that we explicitly told it to not use ORM. Hence why it probably did not use EF Migrations. I also did not see any unit or intergrations tests being created by the agent. I am not sure why it did not create them. Overall for 1.5hrs of prompting and reviewing and 25min of waiting the results are amazing. How long would it have taken to write this by hand?