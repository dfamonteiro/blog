+++
draft = false
date = 2026-12-10T01:14:33+00:00
title = "Reflections on the future of software engineering"
description = ""
slug = ""
authors = ["Daniel Monteiro"]
tags = ["Programming", "Software Engineering", "Opinion"]
categories = []
externalLink = ""
series = []
+++

I keep having the same discussions about AI and LLMs with my work colleagues, and to be frank, I'm getting a bit tired of rehashing the same talking points every 2-3 weeks over lunch. Therefore, I decided to write down my thoughts and opinions on what is set to be the defining technology of the decade and how it will redefine software engineering.

## An undeniable future is coming

As I write these words, the news that [the Riemann hypothesis has been proved by Claude](https://leanprover-community.github.io/blog/posts/riemann-hypothesis/)[^1] is still fresh in my mind. It's hard to overstate the magnitude of this achievement - one of the most notorious problems in mathematics, so difficult in fact that it resisted more than 150 years of analysis by brilliant mathematicians, solved by AI models. Still hard to believe.

[^1]: [Levent Alpöge](https://alpo.ge/) also deserves credit for this monumental milestone.

Originally I wanted to start this chapter by claiming that "LLMs are eating software" as a tip of the hat to [Marc Andreessen's famous essay](https://a16z.com/why-software-is-eating-the-world/), but recent events have forced me to reconsider my position: **LLMs are absolutely devouring Mathematics**, and in doing so are posing serious existential questions regarding the role of mathematicians in... well... mathematics.[^2]

[^2]: I'd like to give a note of support to all the mathematicians that are bound to be affected by these AI systems one way or another.

Oh, and it turns out they are pretty good at cryptography too:

> **Joint statement from Amazon, Anthropic, Apple, Cloudflare, Google, Microsoft, OpenAI, and Oracle on transition to post-quantum cryptography:**
>
> We strongly support the guidance issued by the U.S. government urging organizations to move to the algorithms in the National Institute of Standards and Technology (NIST) Post-Quantum Cryptography (PQC) standards and to accelerate the migration as soon as possible. We are working to support organizations and governments in implementing this change across the Internet. Read more: <https://cfl.re/49fhK3H>
>
> <span>- </span> <span><a href="https://x.com/Cloudflare">@Cloudflare</a></span>, <span><a href="https://x.com/Cloudflare/status/2128331729010115041">03-Dec-2026</a></span>

Underestimate the power of linear algebra at your own peril!

## And what about software engineering?

That's the million dollar question.[^3] Will LLMs "solve" software engineering? I doubt it: mathematics has a completely different level of rigour and verifiability compared to software engineering. That doesn't mean, however, that coding agents won't revolutionize software engineering as we know it.

[^3]: Or to be more economically accurate, the multi-trillion dollar question?

I won't pretend that I know with certainty what the future holds for us software engineers, but I'm more than happy to make some educated guesses.

### The four quadrants of software engineering

To understand how coding agents will impact you, you must first reflect on the type of tasks you do in your daily work:

![A quadrant](/images/artificial-intelligence/Quadrant.excalidraw.png)

Software engineers of different domains and seniority levels are having LLMs impact them in very different ways, and the main reason for this is the type of tasks that they do: if you do tasks that are primarily in category `A`, i.e. with an easily verifiable "definition of done", then you will be able to leverage LLMs to a significant degree; otherwise if you mostly have to deal with open-ended tasks where it's not easy to tell whether or not you've done a good job, you live in category `B` and it's unlikely you are getting many speedups from AI usage.

I've personally found this mental framework a very useful [frame of reference](https://en.wikipedia.org/wiki/Frame_of_reference) to ground how I think about AI[^5], and it serves as the foundation underlying most of my opinions about this topic. And speaking of opinions...

[^5]: For example, mathematics only sits in the top left corner of this chart because it's possible to mechanically verify the correctness of a proof by using a proof assistant such as [Lean](https://lean-lang.org/). Without this perfect oracle, it would be impossible to sustain this rate of mathematical progress.

## Take #1 - There will be four archetypes of software engineering work

![Top half of the quadrant](/images/artificial-intelligence/Take1.excalidraw.png)

### 1. Trivially automatable software development tasks

The types of tasks that can be autonomously performed by agents with little to no human intervention. For example:

- Ticket triage
- Creation of regression tests for open bugs
- Log analysis
- Code refactorings (assuming you have a good test suite)

### 2. Goal-based software engineering

I named this zone "goal-based" software engineering because I want to contrast it with zone `1`, which is mostly well-defined "task-based" software engineering. For lack of a better way to describe it, I'd call this work "stuff that senior/principal software engineers do", such as long-term stewardship of projects/codebases, high-level software architecture, design and development of technically complex features, etc. Not the type of tasks agents excel at due to the lack of an obvious right answer in most cases.

In general I would say these are tasks that require some level of [taste](/posts/philosophy-of-code-design/).

### 3. Agentic loop development

Everything that makes coding agents and LLMs more capable of completing their tasks reliably, such as development of skills, MCPs, CLI tools made specifically for agents, etc.

Fundamentally, the point of this type of work is to shift tasks from zones `2` and `4` to the left, i.e. towards zone `1`. The more to the left a task is, the more reliably an agent can finish a task without needing rework.

### 4. Cooperative software engineering

Software engineering tasks that humans could do by themselves, but by leveraging coding agents they can now do it a lot faster. Standard feature development falls under this umbrella, which therefore means that most of software engineers' time is spent here.

I wonder how this category will look like in the future, especially when taking into consideration that companies are very economically motivated to make feature development as cheap as possible.

## Take #2 - Verification, verification, verification

<figure>
    <img src="/images/artificial-intelligence/verification.png" alt="The Wafer system state loop">
    <figcaption>Me trying to convince my work colleagues that high quality sociable unit tests are the way to go to make coding agents work better with our codebase.</figcaption>
</figure>

Here's an outrageous take: **the quality of your test suite will matter more than the quality of your source code**. And by quality I don't just mean code coverage, I also mean test execution speed: if your tests take hours to run, your agent will have to pick and choose which tests are executed to validate the code changes that were made, which opens the door to PRs with broken tests being merged because doing a full test run is too expensive. You don't want this, trust me.

Do yourself a favour and invest in the [testability](https://martinfowler.com/articles/practical-test-pyramid.html) of your code:

1. Everything that _can_ be covered with unit tests _should_ be covered with unit tests, with some caveats:
    - The only mocks should be the database and other external dependencies. Avoid mocks of "intermediate" interfaces.
    - If your project is extremely reliant on an internal dependency (e.g. a library), the code of this dependency must also be covered by [sociable unit tests](https://martinfowler.com/bliki/UnitTest.html), otherwise you will only be able to sleep at night with a million integration tests which take a lot of time to run.
2. Be frugal, but thorough with integration and E2E tests - make sure every test is worth its execution time in CI.
3. If you're working on distributed systems or more foundational software, look into [deterministic simulation testing](https://antithesis.com/docs/resources/deterministic_simulation_testing/) and [property-based testing](https://antithesis.com/docs/resources/property_based_testing/).

## Take #3 - Beware of [Amdahl's law](https://en.wikipedia.org/wiki/Amdahl%27s_law)

You should spend some time reflecting on what happens if hypothetically the time an engineer spends performing any given task goes to 0. For example: if you invest all your efforts into making backend and frontend development easier for agents, you might accidentally end up in a situation where agents get to have all the fun of developing new features, while you are stuck with the unenviable job of writing tests for the code the LLM made!

Always think ahead to avoid these types of situations.

## Take #4 - The programmer is dead, long live the software engineer

The era of the programmer who simply implements user stories and goes home is over - LLMs will eventually take over this type of work. As standard programming tasks get more and more automated, the role of a software engineer will expand vertically (i.e. [software architecture, high-level stewardship of the codebase](#2-goal-based-software-engineering), responsibilities previously only held by senior engineers) and/or laterally (by becoming domain experts).

## Take #5 - Software engineer/product owner hybrids will take over the world

One of the biggest challenges in product development is that the PO that knows _what_ to build and the software engineer that knows _how_ to build it are two different people, and getting these two personas to work together seamlessly and productively is a massive challenge.

Incidentally, if you happen to be one of the rare cases that not only has a strong product vision but also has serious technical chops, your only limiting factor will be your ability to leverage coding agents. The sky is the limit - good luck, and godspeed!

## Take #6 - Most agentic development problems are actually developer experience problems

Organizations that have invested the necessary resources to make their software development lifecycle as pleasant and effortless as possible will be extremely successful in leveraging coding agents. Everyone else that hasn't taken DevEx seriously will suffer until they get their act together.

## Take #7 - Human writing will become a sign of caring[^4]

[^4]: This take isn't at all related to software engineering but it's a good one to close this blog post.

Every time that I see someone try to pass blatantly AI-generated text off as their own, I have to assume they just **do not care** about what they are writing; and if they don't care about what they are writing, then I can't be bothered reading it. I'm shocked that people and companies surrender their public-facing writing to LLMs so willingly: do you really value your own writing this little?

As people become fed up with AI-generated text, they will come to appreciate human-crafted text as a sign of quality and care, much like a watch lover appreciates the effort that goes into making a Rolex or a Grand Seiko. At least that's my hope.

I care about making sure that my thoughts are reflected, to the best of my ability, in the words I write. That is the reason why every word, every sentence, every paragraph on this website is and will continue to be written by hand.

Because I care.
