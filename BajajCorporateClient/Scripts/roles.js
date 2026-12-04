$(() => {
  let tablebody = $("#rolesTable");
  let apiUrl = "http://localhost:7200/api/roles";
  (async () => {
    let roles = await (await fetch(apiUrl)).json();
    for (const role of roles) {
      var row = `<tr>
            <td>${role.roleId}</td>
            <td>${role.roleName}</td>
            <td>${role.description}</td>
        `;
      tablebody.append(row);
    }
  })();
});
