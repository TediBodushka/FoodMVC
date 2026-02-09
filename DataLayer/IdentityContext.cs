using BusinessLayer;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataLayer
{
    public class IdentityContext
    {
        private readonly UserManager<BusinessLayer.User> userManager;
        private readonly SignInManager<BusinessLayer.User> signInManager;

        public IdentityContext(
            UserManager<BusinessLayer.User> userManager,
            SignInManager<BusinessLayer.User> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public async Task<IdentityResult> Register(BusinessLayer.User user)
        {
            return await userManager.CreateAsync(user, user.Password);
        }

        public async Task<SignInResult> Login(string username, string password)
        {
            return await signInManager.PasswordSignInAsync(username, password, false, false);
        }

        public async Task Logout()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<BusinessLayer.User?> Read(string id)
        {
            return await userManager.FindByIdAsync(id);
        }

        public Task<List<BusinessLayer.User>> ReadAll()
        {
            return Task.FromResult(userManager.Users.ToList());
        }
        public async Task Update(User user)
        {
            await userManager.UpdateAsync(user);
        }

        public async Task Delete(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return;

            await userManager.DeleteAsync(user);
        }
        public async Task ResetPassword(string userId, string newPassword)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return;

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            await userManager.ResetPasswordAsync(user, token, newPassword);
        }


    }
}
