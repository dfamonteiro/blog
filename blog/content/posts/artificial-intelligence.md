+++ 
draft = true
date = 2026-12-03T12:42:06+00:00
title = "Reflections on the future of software engineering"
description = ""
slug = ""
authors = ["Daniel Monteiro"]
tags = []
categories = []
externalLink = ""
series = []
+++

I keep having the same discussions about AI and LLMs with my work colleagues and to be frank, I'm getting a bit tired of rehashing the same talking points every 2-3 weeks over lunch. Therefore, I decided to write down my thoughts and opinions on what is set to be the defining technology of the decade and how it will redefine software engineering.

## An undeniable future is coming

As I write these words, the news that [the Riemann hypothesis has been proved by Claude](https://leanprover-community.github.io/blog/posts/riemann-hypothesis/)[^1] are still fresh in my mind. It's hard to understate the magnitude of this achievement - one of the most notorious problems in mathemathics, so difficult that that it resisted more than 150 years of analysis by brilliant mathematicians, solved by AI models. Still hard to believe.

[^1]: [Levent Alpöge](https://alpo.ge/) also deserves credit for this monumental milestone.

Originally I wanted to start this chapter by claiming that "LLMs are eating software" as a tip of the hat to [Marc Andreessen's famous essay](https://a16z.com/why-software-is-eating-the-world/), but recent events have forced me to reconsider my position: **LLMs are absolutely devouring Mathematics**, and in doing so are posing serious existential questions regarding the role of mathematicians in... well... mathematics.[^2]

[^2]: I'd like to give a note of support to all the mathematicians that are bound to be affected by these AI systems one way or another.

Oh, and it turns out they are pretty good at criptography too:

> **Joint statement from Amazon, Anthropic, Apple, Cloudflare, Google, Microsoft, OpenAI, and Oracle on transition to post-quantum cryptography:**
>
> We strongly support the guidance issued by the U.S. government urging organizations to move to the algorithms in the National Institute of Standards and Technology (NIST) Post-Quantum Cryptography (PQC) standards and to accelerate the migration as soon as possible. We are working to support organizations and governments in implementing this change across the Internet. Read more: <https://cfl.re/49fhK3H>
>
> <span>- </span> <span><a href="https://x.com/Cloudflare">@Cloudflare</a></span>, <span><a href="https://x.com/Cloudflare/status/2128331729010115041">03-Dec-2026</a></span>

Underestimate the power of linear algebra at your own peril!

## And what about software engineering?

That's the million dollar question.[^3] Will LLMs "solve" software engineering? I doubt it: mathematics has a completely different level of rigour and verifiability compared to software engineering. That doesn't mean, however, that coding agents won't revolutionize software engineering.

[^3]: Or to be more economically accurate, the multi-trillion dollar question?

I won't pretend that I know with certainty what the future holds for us software engineers, but I'm more than happy to make some educated guesses.

### The four quadrants of software engineering

To understand how coding agents will impact you, you must first reflect on the type of tasks you do in your daily work:

![A quadrant](/images/artificial-intelligence/Quadrant.excalidraw.png)

Software engineers of different domains and seniority levels are having LLMs impact them in very different ways, and the main reason for this is the type of tasks that they do: if you do tasks that are primarily in category `A`, i.e. with an easily verifiable "definition of done", then you will be able to leverage LLMs to a significant degree; otherwise if you mostly have to deal with open-ended tasks where it's not easy to tell whether or not you've done a good job, you live in category `B` and it's unlikely you are getting many speedups from AI usage.

I've personally found this mental framework a very useful [frame of reference](https://en.wikipedia.org/wiki/Frame_of_reference) to ground how I think about AI, and it serves as the foundation underlying most of most of my opinions about this topic. And speaking of opinions...

## Take #1 - There will be four archetypes of software engineering work

![Top half of the quadrant](/images/artificial-intelligence/Take1.excalidraw.png)

### 1. Trivially automatable software development tasks

The types of tasks that be autonomously performed by agents with little to no human intervention. For example:

- Ticket triage
- Creation of regression tests for open bugs
- Analysis of logs

### 2. Goal-based software engineering

- TODO

### 3. Agentic loop development

Everything that makes coding agents and LLMs more capable of completing their tasks reliably, such as development of skills, MCPs, CLI tools made specifically for agents, etc.

Fundamentally, the point of this type of work is to shift tasks from zones `2` and `4` to the left, i.e. towards zone `1`. The more to the left a task is, the more likely an agent can finish a task without needing rework.

### 4. Cooperative software engineering

- TODO

## Take #2 - Verification, verification, verification

<figure>
    <img src="/images/artificial-intelligence/verification.png" alt="The Wafer system state loop">
    <figcaption>Me trying to convince my colleagues that higher quality tests are the way to go to make coding agents work better with our codebase.</figcaption>
</figure>

<!-- Here's an outrageous take: the quality of your tests will matter more than the quality of your source code. -->

<!-- 

### Take #3 - Developer experience is everything

- Relentlessly optimize your Software development

### Take #4 - Beware of Amdahl's law

### Take #5 - Junior engineer should only have very limited access to AI when they start

### Take #6 - Requirement engineering
### Take #7 - Standard is higher
### Take #8 - Programmer is dead
### Take #8 - The quality of your agentic loops will only be as good as the experience of writing tests
### Take #9 - Authenticity is the new moat
### Take #10 - Fast tests
 -->

<!-- My thoughts can be best summarised by this tweet:

> I don’t care about the Riemann hypothesis I want the AI to figure out cache invalidation
>
> <span>- </span> <span><a href="https://x.com/jacobmparis/">@jacobmparis</a></span>, <span><a href="https://x.com/jacobmparis/status/2124528883827380558">22-Nov-2026</a></span> -->

<!-- At this point, its undeniable that LLMs will have a transformative effect on the -->
<!-- We should pay close attention to what is happenning to mathematics and mathematicians, because some version of it will happen to most forms of knowledge work in the very near future. -->

<!-- The same AI  that solves math struggles with arch tweet -->
<!-- 
and by doing so, role software engineering had changed / being redefined

Are SEs necessary? yes ownership

code generation is really good

the basic laws of human stupidity -> 4 quadrants

To AI or not to AI, that is the question
-> easy/hard to do, easy/hard to verify -->