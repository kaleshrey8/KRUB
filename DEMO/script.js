function toggleForm() {
  const login = document.getElementById("loginForm");
  const signup = document.getElementById("signupForm");

  login.classList.toggle("hidden");
  signup.classList.toggle("hidden");
}