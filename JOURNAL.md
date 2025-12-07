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



Prompt: I want to collaborate on creating an ABOUT.md file... This will be used a context for an AI agent to use later on. The @/project/memory/ABOUT.md needs to be edited. Please have a look at the current structure (do not change it). It needs to be about the client react application that consumes the API implemented in the folder C:\Users\rafae\ai-course\module1\config-service. Thanks
Mode: Act
Context: Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input: @/project/memory/ABOUT.md and C:\Users\rafae\ai-course\module1\config-service
Output: @/project/memory/ABOUT.md
Cost (total cost of the full run): $0.2175
Reflections (narrative assessments of the response): I find it difficult to figure out what should be included and how it should be included. This has helped me a lot more to understand about planning. 


Prompt: Have a look at @/config-service-ui/memory/ABOUT.md . You are a expert front-end senior dev. I now want to create the @/config-service-ui/memory/ARCHITECTURE.md file. What sort of things should I put in it? This is meant to act as the architeture context for the application described in the @/config-service-ui/memory/ABOUT.md  file. We need to think about atomic design of the components, using type script, the testing approach etc. What should be in the file?
Mode: Plan
Context: Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input: as above
Output: @/project/memory/ARCHITECTURE.md
Cost (total cost of the full run): $0.0859
Reflections (narrative assessments of the response): That was alot easier than I thought. Having said that, I am not sure if what I needed to add has been added. Do we only find out once the code cutting starts?

Prompt:I need you to review the files @/config-service-ui\memory as per your memory rules... Are there any missing files? Do we need more context? Please tell me what we need to do? Thanks
Mode: Plan
Context: Clean
Model (LLM model and version): Claude 4.5 Sonnet
Input: as above
Output: @/project/memory/
Cost (total cost of the full run): $0.4377
Reflections (narrative assessments of the response): It did a really good job of reviewing and helping me comeup with the right items in the architecture and other memory files. I can now start to realise that the LLM can help with create a framework too. Too much inception like for me.