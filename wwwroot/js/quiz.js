// Presents one quiz question at a time while retaining all selected answers.
document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("quizForm");
    if (!form) return;
    const questions = [...form.querySelectorAll(".quiz-question")];
    const previous = document.getElementById("previousQuestion");
    const next = document.getElementById("nextQuestion");
    const submit = document.getElementById("submitQuiz");
    const progress = document.getElementById("quizProgress");
    const counter = document.getElementById("questionCounter");
    const percent = document.getElementById("questionPercent");
    const error = document.getElementById("quizError");
    let current = 0;

    const render = () => {
        questions.forEach((question, index) => {
            question.hidden = index !== current;
            question.classList.toggle("active", index === current);
        });
        previous.disabled = current === 0;
        next.hidden = current === questions.length - 1;
        submit.hidden = current !== questions.length - 1;
        const value = Math.round(((current + 1) / questions.length) * 100);
        progress.style.width = `${value}%`;
        counter.textContent = `Question ${current + 1} of ${questions.length}`;
        percent.textContent = `${value}%`;
        error.hidden = true;
    };

    const hasAnswer = () => questions[current].querySelector('input[type="radio"]:checked') !== null;
    next.addEventListener("click", () => {
        if (!hasAnswer()) { error.hidden = false; return; }
        current += 1;
        render();
    });
    previous.addEventListener("click", () => {
        if (current > 0) current -= 1;
        render();
    });
    form.addEventListener("submit", event => {
        if (!hasAnswer()) {
            event.preventDefault();
            error.hidden = false;
        }
    });
    render();
});
