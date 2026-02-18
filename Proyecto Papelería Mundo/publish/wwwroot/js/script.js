

const showPwd = () => {
	let input = document.querySelector("#field")
	if (input.type === "password") {
		input.type = "text"
	} else {
		input.type = "password"
	}
}


