// Adds lightweight reveal, counter and saved theme interactions.
document.addEventListener("DOMContentLoaded", () => {
    const savedTheme = localStorage.getItem("dg-theme");
    if (savedTheme === "dark") document.documentElement.dataset.theme = "dark";

    document.querySelector(".theme-toggle")?.addEventListener("click", () => {
        const isDark = document.documentElement.dataset.theme !== "dark";
        document.documentElement.dataset.theme = isDark ? "dark" : "light";
        localStorage.setItem("dg-theme", isDark ? "dark" : "light");
    });

    const revealTargets = document.querySelectorAll(".feature-card, .course-card, .college-card, .timeline-item, .summary-card");
    if ("IntersectionObserver" in window) {
        const observer = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12 });
        revealTargets.forEach((item, index) => {
            item.classList.add("reveal");
            item.style.setProperty("--reveal-delay", `${Math.min(index % 5, 4) * 70}ms`);
            observer.observe(item);
        });
    }

    const counters = document.querySelectorAll("[data-counter]");
    if ("IntersectionObserver" in window) {
        const counterObserver = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (!entry.isIntersecting) return;
                const target = Number(entry.target.dataset.counter);
                const startedAt = performance.now();
                const animate = now => {
                    const progress = Math.min((now - startedAt) / 900, 1);
                    entry.target.textContent = String(Math.round(target * progress));
                    if (progress < 1) requestAnimationFrame(animate);
                    else if (target !== 4) entry.target.textContent += "+";
                };
                requestAnimationFrame(animate);
                counterObserver.unobserve(entry.target);
            });
        }, { threshold: 0.6 });
        counters.forEach(counter => counterObserver.observe(counter));
    }

    const voiceAssistant = document.querySelector("#voiceAssistant");
    if (voiceAssistant) {
        const startButton = voiceAssistant.querySelector("#voiceStart");
        const startLabel = startButton.querySelector(".microphone-label");
        const transcript = voiceAssistant.querySelector("#voiceTranscript");
        const status = voiceAssistant.querySelector("#voiceStatus");
        const language = voiceAssistant.querySelector("#voiceLanguage");
        const clearButton = voiceAssistant.querySelector("#voiceClear");
        const copyButton = voiceAssistant.querySelector("#voiceCopy");
        let recognition = null;
        let isListening = false;
        let finalTranscript = localStorage.getItem("dg-voice-transcript") || "";

        transcript.value = finalTranscript;

        const setListening = listening => {
            isListening = listening;
            startButton.classList.toggle("is-listening", listening);
            startButton.setAttribute("aria-pressed", String(listening));
            startLabel.textContent = listening ? "Stop listening" : "Start speaking";
            status.textContent = listening ? "Listening..." : "Ready";
        };

        const runCommand = text => {
            const command = text.toLowerCase().trim();
            const routes = [
                ["quiz", "/Quiz"],
                ["college", "/Colleges"],
                ["course", "/Careers"],
                ["career", "/Careers"],
                ["deadline", "/Notifications"],
                ["important date", "/Notifications"],
                ["profile", "/Account/Profile"],
                ["dashboard", "/Dashboard"]
            ];
            const match = routes.find(([keyword]) => command.includes(keyword));
            if (match) {
                status.textContent = `Opening ${match[0]}...`;
                window.location.assign(match[1]);
            }
        };

        transcript.addEventListener("input", () => {
            localStorage.setItem("dg-voice-transcript", transcript.value);
        });

        clearButton.addEventListener("click", () => {
            transcript.value = "";
            localStorage.removeItem("dg-voice-transcript");
            status.textContent = "Transcript cleared";
            transcript.focus();
        });

        copyButton.addEventListener("click", async () => {
            if (!transcript.value.trim()) {
                status.textContent = "Nothing to copy";
                return;
            }
            try {
                await navigator.clipboard.writeText(transcript.value);
                status.textContent = "Copied to clipboard";
            } catch {
                transcript.select();
                status.textContent = "Select the text and copy it manually";
            }
        });

        voiceAssistant.querySelectorAll("[data-command]").forEach(button => {
            button.addEventListener("click", () => {
                transcript.value = button.dataset.command;
                localStorage.setItem("dg-voice-transcript", transcript.value);
                status.textContent = "Command ready";
                runCommand(transcript.value);
            });
        });

        const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
        if (!SpeechRecognition) {
            startButton.disabled = true;
            startLabel.textContent = "Voice unavailable";
            status.textContent = "Voice recognition is not supported in this browser.";
        } else {
            recognition = new SpeechRecognition();
            recognition.continuous = true;
            recognition.interimResults = true;

            recognition.onstart = () => setListening(true);
            recognition.onend = () => setListening(false);
            recognition.onerror = event => {
                setListening(false);
                const messages = {
                    "not-allowed": "Microphone permission was denied.",
                    "no-speech": "No speech detected. Please try again.",
                    "network": "Voice recognition lost network connection.",
                    "audio-capture": "No microphone was found."
                };
                status.textContent = messages[event.error] || "Voice recognition could not start.";
            };
            recognition.onresult = event => {
                let interim = "";
                for (let index = event.resultIndex; index < event.results.length; index++) {
                    const result = event.results[index];
                    if (result.isFinal) finalTranscript += `${result[0].transcript.trim()} `;
                    else interim += result[0].transcript;
                }
                transcript.value = `${finalTranscript}${interim}`.trimStart();
                localStorage.setItem("dg-voice-transcript", transcript.value);
                status.textContent = interim ? "Listening... detecting words" : "Voice captured";
            };

            startButton.addEventListener("click", () => {
                recognition.lang = language.value;
                if (isListening) recognition.stop();
                else {
                    finalTranscript = transcript.value.trim() ? `${transcript.value.trim()} ` : "";
                    try { recognition.start(); } catch { status.textContent = "Voice assistant is already starting."; }
                }
            });

            language.addEventListener("change", () => {
                recognition.lang = language.value;
                status.textContent = `Language changed to ${language.options[language.selectedIndex].text}`;
            });
        }

        transcript.addEventListener("keydown", event => {
            if ((event.ctrlKey || event.metaKey) && event.key === "Enter") {
                runCommand(transcript.value);
            }
        });

        document.addEventListener("keydown", event => {
            if (event.ctrlKey && event.shiftKey && event.key.toLowerCase() === "m" && !startButton.disabled) {
                event.preventDefault();
                startButton.click();
            }
        });
    }

    const voiceSupported = Boolean(window.SpeechRecognition || window.webkitSpeechRecognition);
    const speechFields = document.querySelectorAll(
        "input[type='text'], input:not([type]), textarea, input[type='search'], input[type='email'], input[type='number'], select"
    );

    speechFields.forEach(field => {
        if (field.disabled || field.closest("#voiceAssistant") || field.type === "hidden") return;

        const wrapper = document.createElement("div");
        wrapper.className = "voice-field";
        field.parentNode.insertBefore(wrapper, field);
        wrapper.appendChild(field);

        const microphone = document.createElement("button");
        microphone.type = "button";
        microphone.className = "field-voice-button";
        microphone.setAttribute("aria-label", `Speak into ${field.labels?.[0]?.textContent?.trim() || field.name || "this field"}`);
        microphone.title = "Speak to fill this field";
        microphone.innerHTML = '<i class="bi bi-mic-fill" aria-hidden="true"></i>';
        wrapper.appendChild(microphone);

        if (!voiceSupported) {
            microphone.disabled = true;
            microphone.title = "Voice input is not supported in this browser";
            return;
        }

        let activeRecognition = null;
        microphone.addEventListener("click", () => {
            if (activeRecognition) {
                activeRecognition.stop();
                return;
            }

            const recognition = new (window.SpeechRecognition || window.webkitSpeechRecognition)();
            activeRecognition = recognition;
            const dashboardLanguage = document.querySelector("#voiceLanguage")?.value;
            recognition.lang = dashboardLanguage || (document.documentElement.lang === "hi" ? "hi-IN" : "en-IN");
            recognition.interimResults = true;
            recognition.continuous = false;
            microphone.classList.add("is-listening");
            microphone.setAttribute("aria-pressed", "true");
            field.setAttribute("aria-busy", "true");

            let interimText = "";
            recognition.onresult = event => {
                interimText = "";
                for (let index = event.resultIndex; index < event.results.length; index++) {
                    if (event.results[index].isFinal) {
                        const spokenText = event.results[index][0].transcript.trim();
                        if (field.tagName === "SELECT") {
                            const spoken = spokenText.toLowerCase();
                            const match = Array.from(field.options).find(option =>
                                option.value && (option.text.toLowerCase().includes(spoken) || spoken.includes(option.text.toLowerCase()))
                            );
                            if (match) {
                                field.value = match.value;
                                field.dispatchEvent(new Event("change", { bubbles: true }));
                            }
                        } else {
                            const separator = field.value.trim() ? " " : "";
                            field.value = `${field.value}${separator}${spokenText}`;
                            field.dispatchEvent(new Event("input", { bubbles: true }));
                            field.dispatchEvent(new Event("change", { bubbles: true }));
                        }
                        field.focus();
                    } else {
                        interimText += event.results[index][0].transcript;
                    }
                }
            };

            recognition.onend = () => {
                microphone.classList.remove("is-listening");
                microphone.setAttribute("aria-pressed", "false");
                field.removeAttribute("aria-busy");
                activeRecognition = null;
            };
            recognition.onerror = event => {
                const message = event.error === "not-allowed"
                    ? "Microphone permission denied."
                    : event.error === "no-speech"
                        ? "No speech detected."
                        : "Voice input could not start.";
                field.setAttribute("aria-label", message);
                field.title = message;
            };

            try {
                recognition.start();
            } catch {
                activeRecognition = null;
                microphone.classList.remove("is-listening");
                field.removeAttribute("aria-busy");
            }
        });
    });
});
