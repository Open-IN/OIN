import type { Metadata } from "next";
import { ArrowRight, Github, Users, Zap, Code2, BookOpen, Globe, MessageSquare, ExternalLink } from "lucide-react";
import Link from "next/link";

export const metadata: Metadata = {
  title: "Build Your Tech Career in Africa",
  alternates: { canonical: "https://oin.ng" },
  openGraph: {
    title: "Open Intelligence Network — Build Your Tech Career in Africa",
    url: "https://oin.ng",
    images: [{ url: "/og-default.png", width: 1200, height: 630 }],
  },
};

const faqSchema = {
  "@context": "https://schema.org",
  "@type": "FAQPage",
  mainEntity: [
    {
      "@type": "Question",
      name: "Do I need to know how to code to join OIN?",
      acceptedAnswer: {
        "@type": "Answer",
        text: "No. OIN supports multiple career tracks including product management, UI/UX design, QA testing, and operations. You do not need to write code to contribute and grow.",
      },
    },
    {
      "@type": "Question",
      name: "Is OIN free to join?",
      acceptedAnswer: {
        "@type": "Answer",
        text: "Yes. OIN is completely free to join. Members get access to mentorship, open source projects, community sessions, and deployment infrastructure at no cost.",
      },
    },
    {
      "@type": "Question",
      name: "What is the AI EdTech platform?",
      acceptedAnswer: {
        "@type": "Answer",
        text: "An open-source educational platform being built by the OIN community. AI generates personalised tasks as GitHub issues, reviews your code, and adapts as you grow.",
      },
    },
    {
      "@type": "Question",
      name: "Where are OIN members based?",
      acceptedAnswer: {
        "@type": "Answer",
        text: "OIN is open to everyone. Our 25 co-founders are based across Nigeria, the UK, and the USA. Members join from across Africa and the diaspora.",
      },
    },
  ],
};

const TRACKS = [
  { name: "Software Development", color: "#FACC15", bg: "rgba(250,204,21,0.10)", border: "rgba(250,204,21,0.30)" },
  { name: "Product Management",   color: "#22C55E", bg: "rgba(34,197,94,0.10)",  border: "rgba(34,197,94,0.30)" },
  { name: "AI / Machine Learning", color: "#2DD4BF", bg: "rgba(45,212,191,0.10)", border: "rgba(45,212,191,0.30)" },
  { name: "UI / UX Design",       color: "#22C55E", bg: "rgba(34,197,94,0.10)",  border: "rgba(34,197,94,0.30)" },
  { name: "QA / Testing",         color: "#FACC15", bg: "rgba(250,204,21,0.10)", border: "rgba(250,204,21,0.30)" },
  { name: "Operations",           color: "#A78BFA", bg: "rgba(167,139,250,0.10)", border: "rgba(167,139,250,0.30)" },
  { name: "Other Tech Roles",     color: "#4ADE80", bg: "rgba(74,222,128,0.10)", border: "rgba(74,222,128,0.30)" },
];

const WHAT_WE_DO = [
  {
    icon: <Code2 size={22} className="text-oin-green" />,
    title: "Mentorship Through Real Work",
    body: "Members contribute to real codebases, solve real problems, and ship real features — guided by mentors who review their work and hold them accountable.",
  },
  {
    icon: <Github size={22} className="text-oin-green" />,
    title: "Open Source as the Curriculum",
    body: "Our platform and projects are public. Students learn by reading production code, fixing real bugs, and building features that other people actually use.",
  },
  {
    icon: <Zap size={22} className="text-oin-teal" />,
    title: "AI-Augmented Learning Paths",
    body: "AI generates tasks calibrated to each learner's level, reviews their code automatically, and adapts as they grow. Mentors focus on judgment and career guidance.",
  },
  {
    icon: <Users size={22} className="text-oin-purple" />,
    title: "Community Over Credentials",
    body: "A merged pull request says more than a diploma. OIN gives members a public portfolio of real contributions from day one — visible on GitHub forever.",
  },
];

const PHASES = [
  { label: "Phase 1", title: "Nigeria", desc: "Establish the community, onboard the first cohort, prove the model works.", active: true },
  { label: "Phase 2", title: "Pan-Africa", desc: "Expand to Ghana, Kenya, South Africa, Egypt, and other tech hubs.", active: false },
  { label: "Phase 3", title: "Global",    desc: "OIN becomes the place where the world's best practitioners give back.", active: false },
];

const FAQS = [
  { q: "Do I need to know how to code to join OIN?", a: "No. OIN supports multiple career tracks including product management, UI/UX design, QA testing, and operations. You don't need to write code to contribute and grow." },
  { q: "Is OIN free to join?", a: "Yes. OIN is completely free. Members get access to mentorship, open source projects, community sessions, and deployment infrastructure at no cost." },
  { q: "What is the AI EdTech platform?", a: "An open-source platform being built by OIN members. AI generates personalised tasks as GitHub issues, reviews your PRs automatically, and adapts as you grow." },
  { q: "Where are OIN members based?", a: "Our 25 co-founders span Nigeria, the UK, and the USA. Members join from across Africa and the diaspora. Everyone is welcome." },
];

// ─── Shared primitives ───────────────────────────────────────────────────────

function Badge({ children, color = "#22C55E" }: { children: React.ReactNode; color?: string }) {
  return (
    <span
      className="inline-block text-[10px] font-bold uppercase tracking-[0.1em] px-[10px] py-1 rounded-[4px]"
      style={{
        color,
        background: `${color}1A`,
        border: `0.5px solid ${color}4D`,
      }}
    >
      {children}
    </span>
  );
}

function Pill({ name, color, bg, border }: (typeof TRACKS)[0]) {
  return (
    <span
      className="inline-block text-[11px] font-semibold px-[14px] py-1 rounded-[20px]"
      style={{ color, background: bg, border: `0.5px solid ${border}` }}
    >
      {name}
    </span>
  );
}

function Divider() {
  return <div className="w-12 h-[3px] bg-oin-green rounded-full mb-4" />;
}

// ─── Nav ─────────────────────────────────────────────────────────────────────

function Nav() {
  return (
    <header className="fixed top-0 left-0 right-0 z-50 border-b border-[rgba(34,197,94,0.12)] bg-[rgba(11,26,16,0.85)] backdrop-blur-md">
      <nav
        aria-label="Main navigation"
        className="mx-auto flex max-w-container items-center justify-between px-6 py-4"
      >
        <Link href="/" className="text-oin-text font-extrabold text-lg tracking-tight">
          OIN<span className="text-oin-green">.</span>
        </Link>
        <div className="hidden md:flex items-center gap-8 text-[14px] font-medium text-oin-muted">
          <Link href="/about"     className="hover:text-oin-text transition-colors">About</Link>
          <Link href="/tracks"    className="hover:text-oin-text transition-colors">Tracks</Link>
          <Link href="/platform"  className="hover:text-oin-text transition-colors">Platform</Link>
          <Link href="/community" className="hover:text-oin-text transition-colors">Community</Link>
          <Link href="/events"    className="hover:text-oin-text transition-colors">Events</Link>
        </div>
        <a
          href="https://discord.gg/your-invite"
          className="hidden md:inline-flex items-center gap-2 bg-oin-green text-oin-dark font-extrabold text-[14px] px-5 py-2.5 rounded-[8px] hover:opacity-90 transition-opacity"
        >
          Join the Community
        </a>
      </nav>
    </header>
  );
}

// ─── Hero ─────────────────────────────────────────────────────────────────────

function Hero() {
  return (
    <section
      aria-labelledby="hero-heading"
      className="grid-bg relative min-h-screen flex items-center pt-24 pb-section"
    >
      {/* decorative glow circles */}
      <div className="pointer-events-none absolute inset-0 overflow-hidden">
        <div className="absolute -top-32 -left-32 w-[600px] h-[600px] rounded-full bg-oin-green opacity-[0.03]" />
        <div className="absolute -bottom-32 -right-32 w-[500px] h-[500px] rounded-full bg-oin-teal opacity-[0.03]" />
      </div>

      <div className="relative mx-auto max-w-container px-6">
        <div className="max-w-[680px]">
          <Badge color="#22C55E">Open Intelligence Network</Badge>

          <h1
            id="hero-heading"
            className="mt-6 text-[52px] md:text-[64px] font-extrabold leading-tight text-oin-text"
          >
            Mentorship at scale.{" "}
            <span className="text-oin-yellow">Starting in Nigeria.</span>{" "}
            Built for the world.
          </h1>

          <p className="mt-6 text-[18px] leading-relaxed text-oin-muted max-w-prose">
            OIN is a living network where experienced practitioners guide the next generation of engineers,
            designers, and product thinkers through hands-on work on real projects — in public, with real consequences.
          </p>

          <div className="mt-10 flex flex-wrap gap-4">
            <a
              href="https://discord.gg/your-invite"
              className="inline-flex items-center gap-2 bg-oin-green text-oin-dark font-extrabold text-[15px] px-8 py-3.5 rounded-[8px] hover:opacity-90 transition-opacity"
            >
              Join the Community <ArrowRight size={16} />
            </a>
            <a
              href="https://live.zoho.eu/djww-wfp-mvr"
              target="_blank"
              rel="noopener noreferrer"
              className="inline-flex items-center gap-2 border border-oin-green text-oin-green font-semibold text-[15px] px-8 py-3.5 rounded-[8px] hover:bg-[rgba(34,197,94,0.08)] transition-colors"
            >
              Register for Webinar <ExternalLink size={15} />
            </a>
          </div>

          <div className="mt-10 flex flex-wrap gap-2">
            {TRACKS.map((t) => (
              <Pill key={t.name} {...t} />
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}

// ─── Stats bar ────────────────────────────────────────────────────────────────

function StatsBar() {
  const stats = [
    { value: "25", label: "Co-founders" },
    { value: "3+", label: "Countries" },
    { value: "7",  label: "Career tracks" },
    { value: "100%", label: "Free to join" },
  ];
  return (
    <div className="border-y border-[rgba(34,197,94,0.12)] bg-oin-bg-mid">
      <div className="mx-auto max-w-container px-6 py-10 grid grid-cols-2 md:grid-cols-4 gap-8">
        {stats.map(({ value, label }) => (
          <div key={label} className="text-center">
            <p className="text-[36px] font-extrabold text-oin-green leading-none">{value}</p>
            <p className="mt-1 text-[14px] text-oin-muted">{label}</p>
          </div>
        ))}
      </div>
    </div>
  );
}

// ─── Problem ──────────────────────────────────────────────────────────────────

function Problem() {
  return (
    <section className="grid-bg py-section">
      <div className="mx-auto max-w-container px-6">
        <div className="max-w-[560px]">
          <Divider />
          <Badge color="#FACC15">The Problem We&apos;re Solving</Badge>
          <h2 className="mt-4 text-[38px] font-extrabold text-oin-text leading-tight">
            Talent is everywhere.<br />
            <span className="text-oin-yellow">Opportunity is not.</span>
          </h2>
          <p className="mt-5 text-[17px] leading-relaxed text-oin-muted">
            Across Nigeria and much of the developing world, there is no shortage of curious,
            motivated, technically capable people. What is scarce is structured mentorship —
            the kind that bridges the gap between &quot;I know the syntax&quot; and &quot;I can ship production software.&quot;
          </p>
          <p className="mt-4 text-[17px] leading-relaxed text-oin-muted">
            Traditional education teaches theory. The job market demands practice. OIN closes that
            gap by putting people to work on real systems, guided by practitioners who have already walked the path.
          </p>
        </div>
      </div>
    </section>
  );
}

// ─── What We Do ───────────────────────────────────────────────────────────────

function WhatWeDo() {
  return (
    <section aria-labelledby="what-we-do-heading" className="py-section bg-oin-bg-mid">
      <div className="mx-auto max-w-container px-6">
        <div className="mb-12">
          <Divider />
          <h2 id="what-we-do-heading" className="text-[38px] font-extrabold text-oin-text">
            What We Do
          </h2>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {WHAT_WE_DO.map(({ icon, title, body }) => (
            <article
              key={title}
              className="rounded-card p-8 border border-[rgba(34,197,94,0.18)]"
              style={{ background: "#1A2E1E" }}
            >
              <div className="flex items-center gap-3 mb-4">
                {icon}
                <h3 className="text-[18px] font-bold text-oin-text">{title}</h3>
              </div>
              <p className="text-[16px] leading-relaxed text-oin-muted max-w-prose">{body}</p>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}

// ─── Career Tracks ────────────────────────────────────────────────────────────

function CareerTracks() {
  const descriptions: Record<string, string> = {
    "Software Development": "Backend, frontend, APIs, infrastructure — build things that run in production.",
    "Product Management":   "Roadmap, specs, user research, prioritisation — own what gets built and why.",
    "AI / Machine Learning": "AI features, model integration, data pipelines — work at the frontier.",
    "UI / UX Design":       "Interfaces, user flows, prototypes, Figma — make products people love.",
    "QA / Testing":         "Test cases, bug tracking, quality assurance — be the last line of defence.",
    "Operations":           "Community workflows, onboarding, documentation — keep everything running.",
    "Other Tech Roles":     "DevOps, data engineering, technical writing, cybersecurity — and more.",
  };

  return (
    <section aria-labelledby="tracks-heading" className="grid-bg py-section">
      <div className="mx-auto max-w-container px-6">
        <div className="mb-12">
          <Divider />
          <Badge color="#22C55E">Career Tracks</Badge>
          <h2 id="tracks-heading" className="mt-4 text-[38px] font-extrabold text-oin-text">
            Find your path.<br />Contribute from day one.
          </h2>
          <p className="mt-4 text-[17px] leading-relaxed text-oin-muted max-w-prose">
            You don&apos;t need to code to belong here. Pick the track that matches where you want to go.
          </p>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {TRACKS.map((track) => (
            <article
              key={track.name}
              className="rounded-card p-8 border"
              style={{
                background: "#1A2E1E",
                borderColor: `rgba(34,197,94,0.18)`,
                borderLeft: `4px solid ${track.color}`,
              }}
            >
              <Pill {...track} />
              <p className="mt-4 text-[15px] leading-relaxed text-oin-muted">
                {descriptions[track.name]}
              </p>
            </article>
          ))}
        </div>
        <div className="mt-10 text-center">
          <Link
            href="/tracks"
            className="inline-flex items-center gap-2 border border-oin-green text-oin-green font-semibold text-[15px] px-8 py-3 rounded-[8px] hover:bg-[rgba(34,197,94,0.08)] transition-colors"
          >
            Explore all tracks <ArrowRight size={15} />
          </Link>
        </div>
      </div>
    </section>
  );
}

// ─── Platform ─────────────────────────────────────────────────────────────────

function Platform() {
  const features = [
    { label: "AI-generated GitHub Issues", desc: "Personalised tasks calibrated to your level, personality, and progress." },
    { label: "Automated PR review",         desc: "Gemini reviews your pull requests before a human mentor touches them." },
    { label: "Sandbox app generation",      desc: "Build and deploy real apps as part of lessons — live on HTTPS, instantly." },
    { label: "Upload your materials",       desc: "Bring your own PDFs, videos, or notes. AI incorporates them into your tasks." },
  ];

  return (
    <section aria-labelledby="platform-heading" className="py-section bg-oin-bg-mid">
      <div className="mx-auto max-w-container px-6 grid grid-cols-1 lg:grid-cols-2 gap-16 items-center">
        <div>
          <Divider />
          <Badge color="#2DD4BF">The Platform</Badge>
          <h2 id="platform-heading" className="mt-4 text-[38px] font-extrabold text-oin-text leading-tight">
            AI EdTech — built by the community, for the community.
          </h2>
          <p className="mt-5 text-[17px] leading-relaxed text-oin-muted max-w-prose">
            Our flagship open-source project is an AI-powered learning platform where GitHub is the classroom,
            Issues are assignments, and PRs are assessments. The AI is the teacher. The mentor is the coach.
          </p>
          <Link
            href="/platform"
            className="inline-flex items-center gap-2 mt-8 bg-oin-green text-oin-dark font-extrabold text-[15px] px-8 py-3.5 rounded-[8px] hover:opacity-90 transition-opacity"
          >
            Learn about the platform <ArrowRight size={16} />
          </Link>
        </div>
        <div className="flex flex-col gap-4">
          {features.map(({ label, desc }) => (
            <div
              key={label}
              className="rounded-card p-6 border border-[rgba(34,197,94,0.18)] accent-bar"
              style={{ background: "#1A2E1E" }}
            >
              <p className="text-[15px] font-bold text-oin-text">{label}</p>
              <p className="mt-1 text-[14px] leading-relaxed text-oin-muted">{desc}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}

// ─── Roadmap ──────────────────────────────────────────────────────────────────

function Roadmap() {
  return (
    <section aria-labelledby="roadmap-heading" className="grid-bg py-section">
      <div className="mx-auto max-w-container px-6">
        <div className="mb-12">
          <Divider />
          <Badge color="#22C55E">Where We&apos;re Going</Badge>
          <h2 id="roadmap-heading" className="mt-4 text-[38px] font-extrabold text-oin-text">
            Local roots. Global standards.
          </h2>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {PHASES.map(({ label, title, desc, active }) => (
            <div
              key={title}
              className="rounded-card p-8 border"
              style={{
                background: "#1A2E1E",
                borderColor: active ? "rgba(34,197,94,0.40)" : "rgba(34,197,94,0.14)",
              }}
            >
              <Badge color={active ? "#22C55E" : "#4ADE80"}>{label}</Badge>
              <h3 className="mt-4 text-[24px] font-extrabold text-oin-text">{title}</h3>
              <p className="mt-3 text-[15px] leading-relaxed text-oin-muted">{desc}</p>
              {active && (
                <p className="mt-4 text-[12px] font-bold text-oin-green uppercase tracking-wider">
                  ● In progress
                </p>
              )}
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}

// ─── Event ────────────────────────────────────────────────────────────────────

function Event() {
  const eventSchema = {
    "@context": "https://schema.org",
    "@type": "Event",
    name: "Building Relevant Tech Skills for Tomorrow — OIN Webinar",
    description:
      "A free webinar on breaking into tech, building with AI, and finding your career path. Hosted by 25+ tech professionals.",
    startDate: "2026-05-23T10:00:00+01:00",
    endDate: "2026-05-23T13:00:00+01:00",
    eventStatus: "https://schema.org/EventScheduled",
    eventAttendanceMode: "https://schema.org/OnlineEventAttendanceMode",
    location: { "@type": "VirtualLocation", url: "https://live.zoho.eu/djww-wfp-mvr" },
    organizer: { "@type": "Organization", name: "Open Intelligence Network", url: "https://oin.ng" },
    offers: {
      "@type": "Offer",
      price: "0",
      priceCurrency: "USD",
      availability: "https://schema.org/InStock",
      url: "https://live.zoho.eu/djww-wfp-mvr",
      validFrom: "2026-05-01",
    },
    image: "https://oin.ng/og-default.png",
  };

  return (
    <section aria-labelledby="event-heading" className="py-section bg-oin-bg-mid">
      <script
        type="application/ld+json"
        dangerouslySetInnerHTML={{ __html: JSON.stringify(eventSchema) }}
      />
      <div className="mx-auto max-w-container px-6">
        <div
          className="rounded-card p-10 md:p-14 border border-[rgba(34,197,94,0.28)]"
          style={{ background: "rgba(34,197,94,0.06)" }}
        >
          <div className="flex flex-col md:flex-row gap-10 items-start md:items-center justify-between">
            <div>
              <Badge color="#FACC15">Free Webinar</Badge>
              <h2 id="event-heading" className="mt-4 text-[32px] font-extrabold text-oin-text leading-tight">
                Building Relevant Tech Skills<br />for Tomorrow
              </h2>
              <p className="mt-3 text-[16px] text-oin-muted">
                Friday, 23rd May 2026 · Zoom (live) + YouTube (stream)
              </p>
              <p className="mt-2 text-[15px] leading-relaxed text-oin-muted max-w-prose">
                How to break into tech, build with AI, and find your career path — whether you code or not.
                Hosted by 25+ tech professionals from Nigeria, the UK, and the USA.
              </p>
            </div>
            <div className="flex flex-col gap-3 shrink-0">
              <a
                href="https://live.zoho.eu/djww-wfp-mvr"
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-2 bg-oin-green text-oin-dark font-extrabold text-[15px] px-8 py-3.5 rounded-[8px] hover:opacity-90 transition-opacity whitespace-nowrap"
              >
                Register — Free <ExternalLink size={15} />
              </a>
              <a
                href="https://addcal.io/e/qrengp5mhtls"
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-2 border border-oin-green text-oin-green font-semibold text-[14px] px-8 py-3 rounded-[8px] hover:bg-[rgba(34,197,94,0.08)] transition-colors whitespace-nowrap"
              >
                Add to Calendar
              </a>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}

// ─── Who Belongs Here ─────────────────────────────────────────────────────────

function WhoBelongs() {
  const groups = [
    {
      title: "Mentors",
      color: "#22C55E",
      desc: "Experienced engineers, designers, PMs, and founders who want to give back in a way that is structured, meaningful, and low-overhead. Not a time sink — a force multiplier.",
    },
    {
      title: "Learners",
      color: "#FACC15",
      desc: "Self-motivated individuals at any stage of their journey who are ready to move from consuming tutorials to building real things. Commitment matters more than current skill level.",
    },
    {
      title: "Contributors",
      color: "#2DD4BF",
      desc: "Professionals who want to contribute to open source, shape the curriculum, or help build the platform itself. Every improvement benefits every member.",
    },
    {
      title: "Partners",
      color: "#A78BFA",
      desc: "Companies, institutions, and organisations that believe in the mission — through sponsorship, job pipelines, or direct collaboration.",
    },
  ];

  return (
    <section aria-labelledby="who-heading" className="grid-bg py-section">
      <div className="mx-auto max-w-container px-6">
        <div className="mb-12">
          <Divider />
          <h2 id="who-heading" className="text-[38px] font-extrabold text-oin-text">
            Who Belongs Here
          </h2>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {groups.map(({ title, color, desc }) => (
            <div
              key={title}
              className="rounded-card p-8 border border-[rgba(34,197,94,0.18)]"
              style={{ background: "#1A2E1E" }}
            >
              <h3 className="text-[20px] font-extrabold mb-3" style={{ color }}>{title}</h3>
              <p className="text-[16px] leading-relaxed text-oin-muted max-w-prose">{desc}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}

// ─── FAQ ──────────────────────────────────────────────────────────────────────

function FAQ() {
  return (
    <section aria-labelledby="faq-heading" className="py-section bg-oin-bg-mid">
      <div className="mx-auto max-w-container px-6">
        <div className="mb-12">
          <Divider />
          <h2 id="faq-heading" className="text-[38px] font-extrabold text-oin-text">
            Common Questions
          </h2>
        </div>
        <div className="flex flex-col gap-4 max-w-[720px]">
          {FAQS.map(({ q, a }) => (
            <div
              key={q}
              className="rounded-card p-8 border border-[rgba(34,197,94,0.18)] accent-bar"
              style={{ background: "#1A2E1E" }}
            >
              <p className="text-[17px] font-bold text-oin-text mb-3">{q}</p>
              <p className="text-[15px] leading-relaxed text-oin-muted">{a}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}

// ─── Join CTA ─────────────────────────────────────────────────────────────────

function JoinCTA() {
  return (
    <section aria-labelledby="join-heading" className="grid-bg py-section">
      <div className="mx-auto max-w-container px-6 text-center">
        <Badge color="#22C55E">Get Involved</Badge>
        <h2 id="join-heading" className="mt-6 text-[42px] font-extrabold text-oin-text leading-tight">
          The network is only as strong<br />as the people who show up.
        </h2>
        <p className="mt-5 text-[18px] leading-relaxed text-oin-muted mx-auto max-w-prose">
          OIN is being built in the open. Whether you are a practitioner who wants to give back,
          a learner ready for a different kind of challenge, or a partner who sees the same gap we see —
          we want to hear from you.
        </p>
        <div className="mt-10 flex flex-wrap justify-center gap-4">
          <a
            href="https://discord.gg/your-invite"
            className="inline-flex items-center gap-2 bg-oin-green text-oin-dark font-extrabold text-[15px] px-10 py-4 rounded-[8px] hover:opacity-90 transition-opacity"
          >
            <MessageSquare size={17} /> Join on Discord
          </a>
          <a
            href="https://github.com/open-intelligence-network"
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex items-center gap-2 border border-oin-green text-oin-green font-semibold text-[15px] px-10 py-4 rounded-[8px] hover:bg-[rgba(34,197,94,0.08)] transition-colors"
          >
            <Github size={17} /> View on GitHub
          </a>
        </div>
      </div>
    </section>
  );
}

// ─── Footer ───────────────────────────────────────────────────────────────────

function Footer() {
  return (
    <footer className="border-t border-[rgba(34,197,94,0.12)] bg-oin-bg py-14">
      <div className="mx-auto max-w-container px-6">
        <div className="flex flex-col md:flex-row justify-between gap-10">
          <div>
            <p className="text-[20px] font-extrabold text-oin-text">
              OIN<span className="text-oin-green">.</span>
            </p>
            <p className="mt-2 text-[14px] text-oin-muted max-w-[280px] leading-relaxed">
              Open Intelligence Network · Founded 2026 · Nigeria, UK, USA
            </p>
            <p className="mt-3 text-[13px] text-oin-dim">
              <a href="mailto:hello@oin.ng" className="hover:text-oin-muted transition-colors">hello@oin.ng</a>
            </p>
          </div>
          <div className="grid grid-cols-2 md:grid-cols-3 gap-8 text-[14px]">
            <div>
              <p className="font-bold text-oin-text mb-3">Community</p>
              <div className="flex flex-col gap-2 text-oin-muted">
                <Link href="/about"     className="hover:text-oin-text transition-colors">About</Link>
                <Link href="/tracks"    className="hover:text-oin-text transition-colors">Career Tracks</Link>
                <Link href="/community" className="hover:text-oin-text transition-colors">Join</Link>
              </div>
            </div>
            <div>
              <p className="font-bold text-oin-text mb-3">Platform</p>
              <div className="flex flex-col gap-2 text-oin-muted">
                <Link href="/platform"  className="hover:text-oin-text transition-colors">AI EdTech</Link>
                <Link href="/events"    className="hover:text-oin-text transition-colors">Events</Link>
                <Link href="/blog"      className="hover:text-oin-text transition-colors">Blog</Link>
              </div>
            </div>
            <div>
              <p className="font-bold text-oin-text mb-3">Connect</p>
              <div className="flex flex-col gap-2 text-oin-muted">
                <a href="https://github.com/open-intelligence-network" target="_blank" rel="noopener noreferrer" className="hover:text-oin-text transition-colors">GitHub</a>
                <a href="https://discord.gg/your-invite"               target="_blank" rel="noopener noreferrer" className="hover:text-oin-text transition-colors">Discord</a>
                <a href="https://twitter.com/oin_community"            target="_blank" rel="noopener noreferrer" className="hover:text-oin-text transition-colors">Twitter / X</a>
              </div>
            </div>
          </div>
        </div>
        <div className="mt-12 pt-6 border-t border-[rgba(34,197,94,0.10)] flex flex-col md:flex-row justify-between items-center gap-4 text-[12px] text-oin-dim">
          <p>© 2026 Open Intelligence Network. Open source. Built in public.</p>
          <div className="flex gap-6">
            <Link href="/privacy" className="hover:text-oin-muted transition-colors">Privacy Policy</Link>
            <Link href="/terms"   className="hover:text-oin-muted transition-colors">Terms of Use</Link>
          </div>
        </div>
      </div>
    </footer>
  );
}

// ─── Page ─────────────────────────────────────────────────────────────────────

export default function HomePage() {
  return (
    <>
      <script
        type="application/ld+json"
        dangerouslySetInnerHTML={{ __html: JSON.stringify(faqSchema) }}
      />
      <Nav />
      <main>
        <Hero />
        <StatsBar />
        <Problem />
        <WhatWeDo />
        <CareerTracks />
        <Platform />
        <Roadmap />
        <Event />
        <WhoBelongs />
        <FAQ />
        <JoinCTA />
      </main>
      <Footer />
    </>
  );
}
