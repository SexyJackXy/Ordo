function showPostion() {
    var createVehicle = document.getElementById('createVehicle');
    var createPostion = document.getElementById('createPostion');

    createVehicle.style.display = 'none';
    createPostion.style.display = 'block';
}

async function submitVehicle() {
    const ivd = {
        name: document.getElementById("name").value,
        typ: document.getElementById("typ").value,
        numberOfSeats: parseInt(document.getElementById("seats").value, 10)
    };

    const res = await fetch("/api/vehicles", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(ivd)
    });

    if (res.ok) {
        const created = await res.json();
        console.log("Angelegt:", created); // enthält die neue Id aus der DB
        showPostion()
    } else {
        alert("Fehler beim Anlegen (" + res.status + ")");
    }
}

async function submitPostion() {
    const ivd = {
        name: document.getElementById("postion").value,
        requirement: document.getElementById("requirement").value,
        career: document.getElementById("career").value,
    };

    console.log(JSON.stringify(ivd));

    const res = await fetch("/api/Postion", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(ivd)
    });

    if (res.ok) {
        const created = await res.json();
        console.log("Empfangen:", created);
    } else {
        const error = await res.text();
        console.error("HTTP-Fehler:", res.status);
        console.error("Backend-Fehler:", error);
    }
}

function Finish(){
    window.location.href = "overview.html"
}