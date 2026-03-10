
function showNotification(title, message, type = "success") {
    // 1. Create the container if it doesn't exist
    let container = document.getElementById('toast-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toast-container';
        container.style.cssText = "position: fixed; top: 20px; right: 20px; z-index: 9999; display: flex; flex-direction: column; gap: 10px;";
        document.body.appendChild(container);
    }

    // 2. Create the Toast element
    const toast = document.createElement('div');
    const accentColor = type === "success" ? "var(--accent)" : "#dc3545";

    // Glassmorphism design consistent with your Mint & Slate theme
    toast.style.cssText = `
        min-width: 280px;
        background: var(--card-inner);
        color: var(--text-main);
        border-left: 5px solid ${accentColor};
        padding: 15px 20px;
        border-radius: 12px;
        box-shadow: 0 10px 30px rgba(0,0,0,0.15);
        backdrop-filter: blur(10px);
        transform: translateX(120%);
        transition: all 0.5s cubic-bezier(0.68, -0.55, 0.265, 1.55);
        display: flex;
        align-items: center;
        gap: 15px;
    `;

    // 3. Set Inner Content
    toast.innerHTML = `
        <div style="background: ${accentColor}20; color: ${accentColor}; border-radius: 50%; width: 35px; height: 35px; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
            <i class="bi ${type === "success" ? "bi-check-circle-fill" : "bi-exclamation-triangle-fill"}"></i>
        </div>
        <div style="flex-grow: 1;">
            <div style="font-weight: 900; text-transform: uppercase; font-size: 0.7rem; letter-spacing: 1px;">${title}</div>
            <div style="font-size: 0.85rem; opacity: 0.8;">${message}</div>
        </div>
    `;

    container.appendChild(toast);

    // 4. Animation Sequence
    // Slide in
    setTimeout(() => { toast.style.transform = "translateX(0)"; }, 100);

    // Fade out and remove after 5 seconds
    setTimeout(() => {
        toast.style.opacity = "0";
        toast.style.transform = "translateY(-20px)";
        setTimeout(() => { toast.remove(); }, 500);
    }, 5000);
}






document.addEventListener('DOMContentLoaded', function () {
    const msg = localStorage.getItem('logoutMessage');
    if (msg) {
        // Show the notification on the NEW page
        showNotification("Success", msg, "success");
        // Clear it so it doesn't show again on refresh
        localStorage.removeItem('logoutMessage');
    }
});


document.addEventListener('DOMContentLoaded', function () {
    const msg = localStorage.getItem('loginMessage');
    if (msg) {
        // Show the notification on the NEW page
        showNotification("Success", msg, "success");
        // Clear it so it doesn't show again on refresh
        localStorage.removeItem('loginMessage');
    }
});

document.addEventListener('DOMContentLoaded', function () {
    const msg = localStorage.getItem('AddCourseMessage');
    if (msg) {
        // Show the notification on the NEW page
        showNotification("Success", msg, "success");
        // Clear it so it doesn't show again on refresh
        localStorage.removeItem('AddCourseMessage');
    }
});


document.addEventListener('DOMContentLoaded', function () {
    const msg = localStorage.getItem('RegisterMessage');
    if (msg) {
        // Show the notification on the NEW page
        showNotification("Success", msg, "success");
        // Clear it so it doesn't show again on refresh
        localStorage.removeItem('RegisterMessage');
    }
});


document.addEventListener('DOMContentLoaded', function () {
    const msg = localStorage.getItem('PasswordUpdateMessage');
    if (msg) {
        // Show the notification on the NEW page
        showNotification("Success", msg, "success");
        // Clear it so it doesn't show again on refresh
        localStorage.removeItem('PasswordUpdateMessage');
    }
});



document.addEventListener('DOMContentLoaded', function () {
    const AddCourseForm = document.getElementById('AddCourseForm');

    if (AddCourseForm) {
        AddCourseForm.addEventListener('submit', function (e) {
            // IMPORTANT: This stops the browser from redirecting to the JSON page
            e.preventDefault();

            const formData = new FormData(this);

            fetch(this.action, {
                method: 'POST',
                body: formData,
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        showNotification("Success", data.message, "success");
                        localStorage.setItem('AddCourseMessage', data.message);
                        window.location.href = data.redirectUrl;
                    } else {
                        showNotification("Error", data.message, "danger");
                    }
                })
                .catch(err => {
                    console.error("Error:", err);
                    showNotification("System Error", "Could not reach the server.", "danger");
                });
        });
    }
});











document.addEventListener('DOMContentLoaded', function () {
    const logoutButton = document.getElementById('LogoutButton');

    if (logoutButton) {
        logoutButton.addEventListener('click', function (e) {
            e.preventDefault(); 

            fetch('/Home/Logout', {
                method: 'POST',
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        showNotification(data.message, "success");
                        localStorage.setItem('logoutMessage', data.message);
                        window.location.href = data.redirectUrl;
                    }
                })
                .catch(err => {
                    console.error("Logout Error:", err);
                    window.location.href = '/Home/Login';
                });
        });
    }
});








document.addEventListener('DOMContentLoaded', function () {
    const loginForm = document.getElementById('loginForm');

    if (loginForm) {
        loginForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const btn = document.getElementById('LoginButton');

            btn.disabled = true;
            btn.value = "Authenticating...";

            const formData = new FormData(this);

            fetch('/Home/Login', {
                method: 'POST',
                body: formData
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        showNotification(data.message, "success");
                        localStorage.setItem('logoutMessage', data.message);
                        window.location.href = data.redirectUrl;
                    }
                    else {
                        showNotification("Error", data.message, "danger");

                        btn.disabled = false;
                        btn.value = "Login";
                    }
                })

                .catch(err => {
                    console.error("Login Error:", err);
                    window.location.href = '/Home/Login';
                });
        });
    }
});






document.addEventListener('DOMContentLoaded', function () {
    const RegisterForm = document.getElementById('RegisterForm');

    if (RegisterForm) {
        RegisterForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const btn = document.getElementById('RegisterButton');

            btn.disabled = true;
            btn.value = "Registering...";

            const formData = new FormData(this);

            fetch('/Home/Register', {
                method: 'POST',
                body: formData
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        showNotification(data.message, "success");
                        localStorage.setItem('RegisterMessage', data.message);
                        window.location.href = data.redirectUrl;
                    }
                    else {
                        showNotification("Error", data.message, "danger");
                        btn.disabled = false;
                        btn.value = "Register";
                    }
                })

                .catch(err => {
                    console.error("Register Error:", err);
                    window.location.href = '/Home/Register';
                });
        });
    }
});







document.addEventListener('DOMContentLoaded', function () {
    const ForgetForm = document.getElementById('ForgetForm');

    if (ForgetForm) {
        ForgetForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const btn = document.getElementById('FindStudentButton');

            btn.disabled = true;
            btn.value = "Searching...";

            const formData = new FormData(this);

            fetch('/Home/Forget', {
                method: 'POST',
                body: formData
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        document.getElementById('HiddenStudentName').value = data.studentName;
                        const resetSection = document.getElementById('ResetPasswordSection');
                        resetSection.style.display = 'block';

                        resetSection.scrollIntoView({ behavior: 'smooth' });

                        btn.disabled = false;
                        btn.value = "Found";
                        btn.classList.replace('btn-primary', 'btn-secondary');
                    }
                    else {
                        showNotification("Error", data.message, "danger");
                        btn.disabled = false;
                        btn.value = "Find Student";
                    }
                })


                .catch(err => {
                    console.error("Register Error:", err);
                    window.location.href = '/Home/Register';
                });
        });
    }
});






document.addEventListener('DOMContentLoaded', function () {
    const ChangePasswordForm = document.getElementById('ChangePasswordForm');

    if (ChangePasswordForm) {
        ChangePasswordForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const btn = document.getElementById('ChangePasswordButton');

            btn.disabled = true;
            btn.value = "Updating...";

            const formData = new FormData(this);

            fetch('/Home/ChangePassword', {
                method: 'POST',
                body: formData
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        showNotification(data.message, "success");
                        localStorage.setItem('PasswordUpdateMessage', data.message);
                        window.location.href = data.redirectUrl;
                    }
                    else {
                        showNotification("Error", data.message, "danger");
                        btn.disabled = false;
                        btn.value = "Update Password";
                    }
                })


                .catch(err => {
                    console.error("Register Error:", err);
                    window.location.href = '/Home/Register';
                });
        });
    }
});




document.addEventListener('DOMContentLoaded', function () {
    const addBtn = document.getElementById('AddCourse');
    const container = document.getElementById('AddCourseContainer');

    if (addBtn) {
        addBtn.addEventListener('click', function (e) {
            e.preventDefault();

            // Fetch the Partial View from the server
            fetch('/Home/AddCoursePartial')
                .then(response => {
                    if (!response.ok) throw new Error('Failed to load view');
                    return response.text(); 
                })
                .then(html => {
                    container.innerHTML = html;
                    container.scrollIntoView({ behavior: 'smooth' });
                    document.getElementById('AddCourseContainer2').innerHTML = "";
                })
                .catch(err => {
                    console.error("Load Error:", err);
                    showNotification("Error", "Could not load the add course form.", "danger");
                });
        });
    }
});








document.addEventListener('DOMContentLoaded', function () {
    const dltBtn = document.getElementById('DeleteCourse');
    const container = document.getElementById('AddCourseContainer');

    if (dltBtn) {
        dltBtn.addEventListener('click', function (e) {
            e.preventDefault();

            fetch('/Home/DeleteCourse')
                .then(response => {
                    if (!response.ok) throw new Error('Failed to load view');
                    return response.text();
                })
                .then(html => {
                    container.innerHTML = html;
                    container.scrollIntoView({ behavior: 'smooth' });
                    document.getElementById('AddCourseContainer2').innerHTML = "";
                })
                .catch(err => {
                    console.error("Load Error:", err);
                    showNotification("Error", "Could not load the add course form.", "danger");
                });
        });
    }
});








document.addEventListener('submit', function (e) {
    if (e.target && e.target.id === 'DeleteCourseForm') {
        e.preventDefault(); 

        const form = e.target;
        const formData = new FormData(form);

        fetch(form.action, {
            method: 'POST',
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    showNotification("Success", data.message, "success");
                    document.getElementById('AddCourseContainer').innerHTML = "";
                    document.getElementById('AddCourseContainer2').innerHTML = "";
                }
            })
            .catch(err => console.error("Submit Error:", err));
    }
});





document.addEventListener('DOMContentLoaded', function () {
    const EditBtn = document.getElementById('EditCourse');
    const container = document.getElementById('AddCourseContainer');

    if (EditBtn) {
        EditBtn.addEventListener('click', function (e) {
            e.preventDefault();

            fetch('/Home/EditCourse')
                .then(response => {
                    if (!response.ok) throw new Error('Failed to load view');
                    return response.text();
                })
                .then(html => {
                        container.innerHTML = html;
                        container.scrollIntoView({ behavior: 'smooth' });
                    })
                .catch(err => {
                    console.error("Load Error:", err);
                    showNotification("Error", "Could not load the add course form.", "danger");
                });
        });
    }
});


document.addEventListener('submit', function (e) {
    if (e.target && e.target.id === 'EditCourseForm') {
        e.preventDefault();

        const form = e.target;
        const formData = new FormData(form);
        const container = document.getElementById('AddCourseContainer2');

        fetch(form.action, {
            method: 'POST',
            body: formData
        })
            .then(response => {
                    if (!response.ok) throw new Error('Failed to load view');
                    return response.text();
                })
                .then(html => {
                    container.innerHTML = html;
                    container.scrollIntoView({ behavior: 'smooth' });
                })
                .catch(err => {
                    console.error("Load Error:", err);
                    showNotification("Error", "Could not load the edit course form.", "danger");
                });
    }
});


document.addEventListener('submit', function (e) {
    if (e.target && e.target.id === 'EditCourseFormFinal') {
        e.preventDefault();

        const form = e.target;
        const formData = new FormData(form);

        fetch(form.action, {
            method: 'POST',
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    showNotification("Success", data.message, "success");
                    document.getElementById('AddCourseContainer2').innerHTML = "";
                }
            })
            .catch(err => console.error("Submit Error:", err));
    }
});


