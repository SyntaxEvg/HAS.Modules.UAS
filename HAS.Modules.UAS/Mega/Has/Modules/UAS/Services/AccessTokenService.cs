using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.EntityFrameworkCore;

namespace Mega.Has.Modules.UAS.Services
{
    public class AccessTokenService : IAccessTokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICryptoService _cryptoService;

        public AccessTokenService(ApplicationDbContext context, ICryptoService cryptoService)
        {
            _context = context;
            _cryptoService = cryptoService;
        }

        public async Task<IEnumerable<AccessToken>> GetAllTokens(TokenKind kind)
        {
            var query = _context.AccessTokens
                .Include(x => x.UserClaims)
                .Where(c => c.Kind == kind)
                .AsNoTracking();

            return await Task.FromResult(query.ToArray());
        }

        public async Task<IEnumerable<AccessToken>> GetActiveTokens(TokenKind kind)
        {
            var query = _context.AccessTokens
                .Include(x => x.UserClaims)
                .Where(c => c.Kind == kind && (!c.ExpirationDate.HasValue || c.ExpirationDate.Value > DateTime.UtcNow))
                .AsNoTracking();

            return await Task.FromResult(query.ToArray());
        }

        public async Task<int> SaveToken(AccessToken token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            token.Password = _cryptoService.HashPassword(token.Password);
            _context.AccessTokens.Add(token);
            await _context.SaveChangesAsync();

            return token.Id;
        }

        public async Task UpdateToken(AccessToken token, string oldPassword)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            if (!string.IsNullOrEmpty(token.Password))
            {
                InsertCurrentPasswordInOldPasswordsList(token.Id, oldPassword);
                token.Password = _cryptoService.HashPassword(token.Password);
            }

            _context.AccessTokens.Update(token);
            await _context.SaveChangesAsync();
        }

        public void InsertCurrentPasswordInOldPasswordsList(int tokenId, string oldPassword)
        {
            if (!string.IsNullOrEmpty(oldPassword))
            {
                var oldPasswordsToRemove = _context.OldPasswords
                    .Where(op => op.AccessTokenId == tokenId)
                    .OrderByDescending(op => op.CreationDate)
                    .Skip(3);

                if (oldPasswordsToRemove.Any())
                {
                    _context.OldPasswords.RemoveRange(oldPasswordsToRemove);
                }

                _context.OldPasswords.Add(new OldPassword
                {
                    AccessTokenId = tokenId,
                    CreationDate = DateTime.UtcNow,
                    Password = oldPassword
                });
            }
        }

        public async Task DeleteToken(int tokenId)
        {
            var token = _context.AccessTokens
                .Include(x => x.UserClaims)
                .FirstOrDefault(c => c.Id == tokenId);

            if (token != null)
            {
                _context.AccessTokens.Remove(token);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<AccessToken> GetTokenAsync(string tokenName)
        {
            return await _context.AccessTokens
                .Include(x => x.UserClaims)
                .FirstOrDefaultAsync(c =>
                    (!c.ExpirationDate.HasValue || c.ExpirationDate.Value > DateTime.Now) &&
                    c.TokenName == tokenName);
        }

        public async Task<AccessToken> GetTokenByIdAsync(int id)
        {
            return await _context.AccessTokens
                .Include(x => x.UserClaims)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Методы для интерфейса IAccessTokenService (если есть дополнительные)
        public async Task CreateAsync(AccessToken token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            _context.AccessTokens.Add(token);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AccessToken token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            _context.AccessTokens.Update(token);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(AccessToken token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            _context.AccessTokens.Remove(token);
            await _context.SaveChangesAsync();
        }
    }
}